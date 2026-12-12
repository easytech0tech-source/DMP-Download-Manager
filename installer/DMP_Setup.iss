[Setup]
AppName=DMP - Download Manager Premium
AppVersion=1.0.0
DefaultDirName={autopf}\DMP
DefaultGroupName=DMP
OutputDir=Output
OutputBaseFilename=DMP_Setup_v1.0.0
Compression=lzma2
SolidCompression=yes
ArchitecturesInstallIn64BitMode=x64

[Files]
Source: "..\src\DMP.UI\bin\Release\net48\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\DMP"; Filename: "{app}\DMP.exe"
Name: "{autodesktop}\DMP"; Filename: "{app}\DMP.exe"

[Run]
Filename: "{app}\DMP.exe"; Flags: nowait postinstall skipifsilent
