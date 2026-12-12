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
; مسار المصدر الصحيح لملفات البناء
Source: "..\src\DMP.UI\bin\Release\net48\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
; إنشاء الأيقونات
Name: "{group}\DMP"; Filename: "{app}\DMP.exe"
Name: "{autodesktop}\DMP"; Filename: "{app}\DMP.exe"; Tasks: desktopicon

[Tasks]
; خيار إنشاء أيقونة على سطح المكتب
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Run]
; تشغيل البرنامج بعد التثبيت
Filename: "{app}\DMP.exe"; Flags: nowait postinstall skipifsilent
