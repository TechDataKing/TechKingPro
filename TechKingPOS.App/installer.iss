#define MyAppName "TechKingPro"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "TechDataKing"
#define MyAppExeName "TechKingPOS.App.exe"

[Setup]
AppId={{TechKingPro}}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={commonpf}\TechKingPro
DefaultGroupName=TechKingSmartProd
DisableProgramGroupPage=yes
OutputDir=Installer
OutputBaseFilename=TechKingPro_{#MyAppVersion}
Compression=lzma
SolidCompression=yes
WizardStyle=modern
SetupIconFile=Assets\TechKingPOS.ico
UninstallDisplayIcon={app}\{#MyAppExeName}

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Files]
Source: "bin\Release\net8.0-windows\win-x64\publish\*"; DestDir: "{app}"; Flags: recursesubdirs ignoreversion

[Icons]
Name: "{group}\TechKingPro"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\TechKingPro"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Tasks]
Name: "desktopicon"; Description: "Create a desktop icon"; Flags: unchecked

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Launch TechKingSmartProd"; Flags: nowait postinstall skipifsilent
