; =====================================================================
; OpenUtau AI assistant - Inno Setup 安装脚本
; 用途：把 OpenUtau.AiPlugin.dll 安装到 OpenUtau 的 Plugins 目录
;       安装完成后可选自动启动 OpenUtau
;
; 只装「核心」程序集：OpenUtau.AiPlugin.Host.dll 是 .oudep 包内部用的宿主层，
; 走 Plugins 目录的传统安装不需要它，装了反而会多出一套菜单。
;
; 版本号优先级：命令行 /DMyAppVersion=X.Y.Z > dist 里 DLL 的文件版本 > 0.0.0-dev
; =====================================================================

#define MyAppName "OpenUtau AI assistant"
#define MyAppShortName "OpenUtauAiPlugin"
#define MyAppPublisher "styisme"
#define MyAppURL "https://github.com/styisme/OpenUtau-AiPlugin"

#ifndef MyAppVersion
  #if FileExists("..\dist\OpenUtau.AiPlugin.dll")
    ; csproj 的 <Version> 会写进文件版本，所以不必在两处手抄版本号。
    #define MyAppVersion GetFileVersion("..\dist\OpenUtau.AiPlugin.dll")
  #else
    #define MyAppVersion "0.0.0-dev"
  #endif
#endif

[Setup]
AppId={{E2618575-5D7E-4387-B27E-325B548BFC38}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppVerName={#MyAppName} {#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}
AppUpdatesURL={#MyAppURL}/releases
; 默认目录由脚本探测：便携版装到 exe 同级 Plugins，安装版装到「文档\OpenUtau\Plugins」
DefaultDirName={code:GetDefaultDir}
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
OutputDir=.\dist
OutputBaseFilename={#MyAppShortName}-v{#MyAppVersion}-Setup
Compression=lzma2
SolidCompression=yes
; 纯托管 DLL，写的是用户可写目录，不限制 CPU 架构、也不要管理员权限
PrivilegesRequired=lowest
WizardStyle=modern
UninstallDisplayName={#MyAppName}
LicenseFile=..\LICENSE

#if FileExists("..\icon.ico")
SetupIconFile=..\icon.ico
#endif
#if FileExists("wizard-large.bmp")
WizardImageFile=wizard-large.bmp
#endif
#if FileExists("wizard-small.bmp")
WizardSmallImageFile=wizard-small.bmp
#endif

[Messages]
; 只覆盖中文界面；英文安装走 Inno 自带文案
chinese.WelcomeLabel1=欢迎安装 OpenUtau AI 助手
chinese.WelcomeLabel2=这个插件给 OpenUtau 的主窗口加上 AI 菜单，让本地或云端模型直接读写你的工程。%n%n安装前请确保 OpenUtau 已完全关闭，否则插件 DLL 会被锁定。
chinese.FinishedLabel=安装完成！启动 OpenUtau 后，菜单栏的「帮助」前面会多出「AI」。

[Languages]
Name: "chinese"; MessagesFile: "compiler:Languages\ChineseSimplified.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"

[Files]
; 核心 DLL（构建产物）。传统安装只需要这一个文件。
Source: "..\dist\OpenUtau.AiPlugin.dll"; DestDir: "{app}"; Flags: ignoreversion

; 使用说明：方便装完直接看，不覆盖用户改过的同名文件
Source: "..\docs\使用说明.md"; DestDir: "{app}"; DestName: "OpenUtauAiPlugin-使用说明.md"; Flags: onlyifdoesntexist

[Run]
; 安装完成后勾选启动 OpenUtau（仅找到 OpenUtau.exe 时显示）
Filename: "{code:GetOpenUtauPath}"; Description: "启动 OpenUtau"; Flags: postinstall nowait skipifsilent; Check: HasOpenUtau

; 安装完成后勾选查看使用说明
Filename: "{app}\OpenUtauAiPlugin-使用说明.md"; Description: "查看使用说明"; Flags: shellexec postinstall skipifsilent

[Code]
var
  OpenUtauPath: String;
  OpenUtauFound: Boolean;

// ---------------------------------------------------------------
// 判断某个 OpenUtau.exe 所在的构建把数据放在哪里
//   OpenUtau 的 PathManager：exe 同级存在 installed.txt 时为「安装版」，
//   数据在 <文档>\OpenUtau；否则为便携版，数据就在 exe 同级。
// ---------------------------------------------------------------
function PluginsDirOfExe(Exe: String): String;
var
  ExeDir: String;
begin
  ExeDir := ExtractFilePath(Exe);
  if FileExists(ExeDir + 'installed.txt') then
    Result := ExpandConstant('{userdocs}\OpenUtau\Plugins')
  else
    Result := ExeDir + 'Plugins';
end;

// ---------------------------------------------------------------
// 探测 OpenUtau.exe 的常见位置（与音素器插件保持一致）
// ---------------------------------------------------------------
function FindOpenUtau(): String;
var
  Candidates: array[0..11] of String;
  I: Integer;
begin
  Result := '';

  Candidates[0]  := ExpandConstant('{userdocs}\OpenUtau\OpenUtau.exe');
  Candidates[1]  := ExpandConstant('{userdocs}\OpenUtau-win-x64\OpenUtau.exe');
  Candidates[2]  := ExpandConstant('{userdocs}\OpenUtau-win-x64 (1)\OpenUtau.exe');
  Candidates[3]  := ExpandConstant('{userdocs}\OpenUtau\App\OpenUtau.exe');
  Candidates[4]  := ExpandConstant('{userdesktop}\OpenUtau\OpenUtau.exe');
  Candidates[5]  := ExpandConstant('{userdesktop}\OpenUtau-win-x64\OpenUtau.exe');
  Candidates[6]  := ExpandConstant('{pf}\OpenUtau\OpenUtau.exe');
  Candidates[7]  := ExpandConstant('{pf32}\OpenUtau\OpenUtau.exe');
  Candidates[8]  := ExpandConstant('{sd}\OpenUtau\OpenUtau.exe');
  Candidates[9]  := ExpandConstant('{sd}\OpenUtau-win-x64\OpenUtau.exe');
  Candidates[10] := ExpandConstant('{userappdata}\OpenUtau\OpenUtau.exe');
  Candidates[11] := ExpandConstant('{localappdata}\OpenUtau\OpenUtau.exe');

  for I := 0 to 11 do
  begin
    if FileExists(Candidates[I]) then
    begin
      Result := Candidates[I];
      exit;
    end;
  end;
end;

// ---------------------------------------------------------------
// 默认安装目录：优先跟随探测到的 OpenUtau，其次看「文档\OpenUtau」是否存在
// ---------------------------------------------------------------
function GetDefaultDir(Param: String): String;
var
  DocsDir: String;
begin
  if OpenUtauFound then
  begin
    Result := PluginsDirOfExe(OpenUtauPath);
    exit;
  end;

  DocsDir := ExpandConstant('{userdocs}\OpenUtau\Plugins');
  if DirExists(DocsDir) then
  begin
    Result := DocsDir;
    exit;
  end;

  DocsDir := ExpandConstant('{userdocs}\OpenUtau');
  if DirExists(DocsDir) then
  begin
    Result := DocsDir + '\Plugins';
    exit;
  end;

  Result := ExpandConstant('{userdocs}\OpenUtau\Plugins');
end;

// ---------------------------------------------------------------
// 安装前检查：OpenUtau 是否在运行 + 探测路径
// ---------------------------------------------------------------
function InitializeSetup(): Boolean;
var
  ResultCode: Integer;
begin
  Result := True;

  OpenUtauPath := FindOpenUtau();
  OpenUtauFound := (OpenUtauPath <> '');

  // OpenUtau 在运行时 DLL 被锁定，装完也不会生效
  if Exec('cmd.exe', '/C tasklist /FI "IMAGENAME eq OpenUtau.exe" /NH | find /I "OpenUtau.exe"',
          '', SW_HIDE, ewWaitUntilTerminated, ResultCode) then
  begin
    if ResultCode = 0 then
    begin
      if MsgBox('检测到 OpenUtau 正在运行。' + #13#10 + #13#10 +
                '插件 DLL 会被锁定，安装可能失败或装完不生效。' + #13#10 + #13#10 +
                '是否继续安装？',
                mbConfirmation, MB_YESNO) = IDNO then
      begin
        Result := False;
        exit;
      end;
    end;
  end;
end;

// ---------------------------------------------------------------
// 供 [Run] 段调用
// ---------------------------------------------------------------
function GetOpenUtauPath(Param: String): String;
begin
  Result := OpenUtauPath;
end;

function HasOpenUtau(): Boolean;
begin
  Result := OpenUtauFound;
end;

// ---------------------------------------------------------------
// 安装完成提示
// ---------------------------------------------------------------
procedure CurStepChanged(CurStep: TSetupStep);
var
  Msg: String;
begin
  if (CurStep = ssPostInstall) and (not WizardSilent) then
  begin
    Msg := '安装完成！' + #13#10 + #13#10 +
           '启动 OpenUtau 后，菜单栏「帮助」前面会多出「AI」。' + #13#10 + #13#10 +
           '首次点开任何 AI 菜单项会先弹出设置窗口：本地模型填 Ollama / llama.cpp / LM Studio 的地址，' +
           '云端模型填 Base URL 并把 API Key 放进环境变量。';

    if not OpenUtauFound then
    begin
      Msg := Msg + #13#10 + #13#10 +
             '（未自动找到 OpenUtau.exe，请手动启动 OpenUtau）';
    end;

    MsgBox(Msg, mbInformation, MB_OK);
  end;
end;

// ---------------------------------------------------------------
// 卸载前提醒：设置文件属于用户数据，不随卸载删除
// ---------------------------------------------------------------
procedure CurUninstallStepChanged(CurStep: TUninstallStep);
begin
  if (CurStep = usPostUninstall) and (not UninstallSilent) then
  begin
    MsgBox('插件已移除，OpenUtau 恢复到原样。' + #13#10 + #13#10 +
           'AI 设置文件仍保留在 OpenUtau 数据目录的 AiPlugin\settings.json，' +
           '需要彻底清理时请手动删除。', mbInformation, MB_OK);
  end;
end;
