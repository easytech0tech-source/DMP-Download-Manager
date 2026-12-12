[Setup]
AppName=DMP - Download Manager Premium
AppVersion=1.0.0
DefaultDirName={autopf}\DMP
DefaultGroupName=DMP
OutputDir=Output
OutputBaseFilename=DMP_Setup_v1.0.0
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=admin

; دعم Win7 وأحدث
MinVersion=6.1sp1

; تثبيت 32-bit افتراضياً، و 64-bit إن توفر
ArchitecturesInstallIn64BitMode=x64
ArchitecturesAllowed=x86 x64

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "Create a &desktop icon"; GroupDescription: "Additional icons:"
Name: "startup"; Description: "Start DMP with Windows"; GroupDescription: "Startup options:"

[Files]
Source: "..\src\DMP.UI\bin\Release\net48\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\DMP"; Filename: "{app}\DMP.exe"
Name: "{group}\Uninstall DMP"; Filename: "{uninstallexe}"
Name: "{autodesktop}\DMP"; Filename: "{app}\DMP.exe"; Tasks: desktopicon

[Registry]
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; \
    ValueType: string; ValueName: "DMP"; \
    ValueData: """{app}\DMP.exe"""; Flags: uninsdeletevalue; Tasks: startup

[Run]
Filename: "{app}\DMP.exe"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
Type: filesandordirs; Name: "{userappdata}\DMP"
