#define AppName "AutoTheme"
#define AppVersion "1.0.0"

[Setup]
AppId={{B3F1C5A2-7D4E-4C1B-9A55-0A17F00D0001}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher=Robert Santos
DefaultDirName={autopf}\{#AppName}
DefaultGroupName={#AppName}
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
SetupIconFile=Assets/AutoTheme.ico
OutputDir=installer
OutputBaseFilename=AutoTheme-Setup-{#AppVersion}
Compression=lzma2/ultra
SolidCompression=yes
UninstallDisplayName={#AppName}
UninstallDisplayIcon={app}\AutoTheme.exe
CloseApplications=yes

[Languages]
Name: "brazilianportuguese"; MessagesFile: "compiler:Languages\BrazilianPortuguese.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"

[Files]
Source: "publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "Assets/AutoTheme.ico"; DestDir: "{app}"

[Icons]
Name: "{autoprograms}\{#AppName}"; Filename: "{app}\AutoTheme.exe"

[Run]
Filename: "{app}\AutoTheme.exe"; Description: "Iniciar {#AppName}"; Flags: nowait postinstall skipifsilent

[UninstallRun]
Filename: "{sys}\taskkill.exe"; Parameters: "/F /IM AutoTheme.exe"; Flags: runhidden; RunOnceId: "KillApp"

[UninstallDelete]
Type: filesandordirs; Name: "{app}"

[Code]
procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
begin
  if CurUninstallStep = usPostUninstall then
  begin
    RegDeleteValue(HKCU, 'Software\Microsoft\Windows\CurrentVersion\Run', 'AutoTheme');
    RegDeleteKeyIncludingSubkeys(HKCU, 'Software\AutoTheme');
  end;
end;
