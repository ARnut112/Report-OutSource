Imports System.IO
Imports System.Security.Cryptography
Imports System.Text
Imports System.Text.Json
Imports System.Text.RegularExpressions
Imports Microsoft.Data.SqlClient

Public Class DatabaseSettingsService

    Private Shared ReadOnly DpapiEntropy As Byte() =
        Encoding.UTF8.GetBytes("Report-OutSource.DatabaseSettings.v1")

    Private Shared ReadOnly JsonOptions As New JsonSerializerOptions With {
        .WriteIndented = True
    }

    Private Shared ReadOnly DatabaseNamePattern As New Regex(
        "^[A-Za-z0-9_][A-Za-z0-9_\-\.\s]{0,127}$",
        RegexOptions.Compiled)

    Public Shared ReadOnly Property SettingsFilePath As String
        Get
            Dim appDataDir As String = Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData)
            Return Path.Combine(appDataDir, "Report-OutSource", "db-settings.json")
        End Get
    End Property

    Public Shared Function CreateDefaultSettings() As DatabaseSettings
        Return New DatabaseSettings()
    End Function

    Public Shared Function HasSavedSettings() As Boolean
        Return File.Exists(SettingsFilePath)
    End Function

    Public Shared Function LoadSettings() As DatabaseSettings
        Dim path As String = SettingsFilePath
        If Not File.Exists(path) Then
            Return CreateDefaultSettings()
        End If

        Try
            Dim json As String = File.ReadAllText(path, Encoding.UTF8)
            Dim loaded As DatabaseSettings =
                JsonSerializer.Deserialize(Of DatabaseSettings)(json, JsonOptions)

            If loaded Is Nothing Then
                Return CreateDefaultSettings()
            End If

            If String.IsNullOrWhiteSpace(loaded.Server) Then
                loaded.Server = DatabaseSettings.DefaultServer
            End If

            If String.IsNullOrWhiteSpace(loaded.DatabaseName) Then
                loaded.DatabaseName = DatabaseSettings.DefaultDatabaseName
            End If

            loaded.Provider = If(
                String.Equals(loaded.Provider, DatabaseSettings.ProviderSupabase, StringComparison.OrdinalIgnoreCase),
                DatabaseSettings.ProviderSupabase,
                DatabaseSettings.ProviderSqlServer)
            loaded.Username = If(loaded.Username, String.Empty)
            loaded.ProtectedPasswordBase64 = If(loaded.ProtectedPasswordBase64, String.Empty)
            loaded.SupabaseUrl = If(loaded.SupabaseUrl, String.Empty).Trim()
            loaded.ProtectedSupabaseApiKeyBase64 = If(loaded.ProtectedSupabaseApiKeyBase64, String.Empty)
            Return loaded

        Catch ex As Exception
            Throw New ApplicationException(
                "ไม่สามารถอ่านไฟล์ตั้งค่าฐานข้อมูลได้ กรุณาตั้งค่าการเชื่อมต่อใหม่อีกครั้ง", ex)
        End Try
    End Function

    Public Shared Function TryLoadSettings(ByRef errorMessage As String) As DatabaseSettings
        errorMessage = String.Empty
        Try
            Return LoadSettings()
        Catch ex As Exception
            errorMessage = ex.Message
            Return CreateDefaultSettings()
        End Try
    End Function

    Public Shared Sub SaveSettings(settings As DatabaseSettings, plainPassword As String)
        If settings Is Nothing Then
            Throw New ArgumentNullException(NameOf(settings))
        End If

        Dim provider As String = If(
            String.Equals(settings.Provider, DatabaseSettings.ProviderSupabase, StringComparison.OrdinalIgnoreCase),
            DatabaseSettings.ProviderSupabase,
            DatabaseSettings.ProviderSqlServer)

        Dim toSave As New DatabaseSettings With {
            .Provider = provider,
            .Server = If(settings.Server, DatabaseSettings.DefaultServer).Trim(),
            .DatabaseName = If(settings.DatabaseName, DatabaseSettings.DefaultDatabaseName).Trim(),
            .UseWindowsAuth = settings.UseWindowsAuth,
            .Username = If(settings.UseWindowsAuth, String.Empty, If(settings.Username, String.Empty).Trim()),
            .ProtectedPasswordBase64 = String.Empty,
            .SupabaseUrl = If(settings.SupabaseUrl, String.Empty).Trim(),
            .ProtectedSupabaseApiKeyBase64 = If(settings.ProtectedSupabaseApiKeyBase64, String.Empty)
        }

        If provider = DatabaseSettings.ProviderSupabase Then
            toSave.SupabaseUrl = SupabaseClient.NormalizeBaseUrl(toSave.SupabaseUrl)
            If String.IsNullOrWhiteSpace(plainPassword) Then
                Throw New ArgumentException("กรุณากรอก Supabase API Key (anon / publishable key)")
            End If
            toSave.ProtectedSupabaseApiKeyBase64 = ProtectPassword(plainPassword.Trim())
        Else
            ValidateServerName(toSave.Server)
            ValidateDatabaseName(toSave.DatabaseName)

            If Not toSave.UseWindowsAuth Then
                If String.IsNullOrWhiteSpace(toSave.Username) Then
                    Throw New ArgumentException("กรุณากรอก Username สำหรับ SQL Server Authentication")
                End If

                If String.IsNullOrEmpty(plainPassword) Then
                    Throw New ArgumentException("กรุณากรอก Password สำหรับ SQL Server Authentication")
                End If

                toSave.ProtectedPasswordBase64 = ProtectPassword(plainPassword)
            End If
        End If

        Dim targetPath As String = SettingsFilePath
        Dim targetDir As String = Path.GetDirectoryName(targetPath)
        If Not String.IsNullOrEmpty(targetDir) AndAlso Not Directory.Exists(targetDir) Then
            Directory.CreateDirectory(targetDir)
        End If

        Dim tempPath As String = targetPath & ".tmp"
        Dim json As String = JsonSerializer.Serialize(toSave, JsonOptions)
        File.WriteAllText(tempPath, json, Encoding.UTF8)
        File.Move(tempPath, targetPath, overwrite:=True)
        DbConnection.InvalidateCache()
    End Sub

    Public Shared Function ProtectPassword(plainPassword As String) As String
        If String.IsNullOrEmpty(plainPassword) Then
            Return String.Empty
        End If

        Dim plainBytes As Byte() = Encoding.UTF8.GetBytes(plainPassword)
        Dim protectedBytes As Byte() = ProtectedData.Protect(
            plainBytes,
            DpapiEntropy,
            DataProtectionScope.CurrentUser)

        Array.Clear(plainBytes, 0, plainBytes.Length)
        Return Convert.ToBase64String(protectedBytes)
    End Function

    Public Shared Function UnprotectPassword(protectedPasswordBase64 As String) As String
        If String.IsNullOrWhiteSpace(protectedPasswordBase64) Then
            Return String.Empty
        End If

        Try
            Dim protectedBytes As Byte() = Convert.FromBase64String(protectedPasswordBase64)
            Dim plainBytes As Byte() = ProtectedData.Unprotect(
                protectedBytes,
                DpapiEntropy,
                DataProtectionScope.CurrentUser)

            Try
                Return Encoding.UTF8.GetString(plainBytes)
            Finally
                Array.Clear(plainBytes, 0, plainBytes.Length)
            End Try

        Catch ex As CryptographicException
            Throw New ApplicationException(
                "ไม่สามารถถอดรหัสรหัสผ่านที่บันทึกไว้ได้ (ไฟล์ตั้งค่าอาจถูกสร้างจากบัญชีผู้ใช้หรือเครื่องอื่น) กรุณากรอกรหัสผ่านใหม่",
                ex)
        Catch ex As FormatException
            Throw New ApplicationException(
                "ข้อมูลรหัสผ่านที่บันทึกไว้เสียหาย กรุณากรอกรหัสผ่านและบันทึกใหม่",
                ex)
        End Try
    End Function

    Public Shared Function BuildConnectionString(
        settings As DatabaseSettings,
        Optional plainPassword As String = Nothing,
        Optional connectTimeoutSeconds As Integer = 15) As String

        If settings Is Nothing Then
            Throw New ArgumentNullException(NameOf(settings))
        End If

        Dim server As String = If(settings.Server, String.Empty).Trim()
        Dim databaseName As String = If(settings.DatabaseName, String.Empty).Trim()

        ValidateServerName(server)
        ValidateDatabaseName(databaseName)

        Dim builder As New SqlConnectionStringBuilder With {
            .DataSource = server,
            .InitialCatalog = databaseName,
            .TrustServerCertificate = True,
            .ConnectTimeout = Math.Max(3, Math.Min(connectTimeoutSeconds, 60))
        }

        If settings.UseWindowsAuth Then
            builder.IntegratedSecurity = True
        Else
            Dim username As String = If(settings.Username, String.Empty).Trim()
            If String.IsNullOrWhiteSpace(username) Then
                Throw New ArgumentException("กรุณากรอก Username สำหรับ SQL Server Authentication")
            End If

            Dim passwordToUse As String = plainPassword
            If String.IsNullOrEmpty(passwordToUse) Then
                passwordToUse = UnprotectPassword(settings.ProtectedPasswordBase64)
            End If

            If String.IsNullOrEmpty(passwordToUse) Then
                Throw New ArgumentException("กรุณากรอก Password สำหรับ SQL Server Authentication")
            End If

            builder.IntegratedSecurity = False
            builder.UserID = username
            builder.Password = passwordToUse
        End If

        Return builder.ConnectionString
    End Function

    Public Shared Function BuildActiveConnectionString() As String
        Dim settings As DatabaseSettings = LoadSettings()
        Return BuildConnectionString(settings)
    End Function

    Public Shared Async Function TestConnectionAsync(
        settings As DatabaseSettings,
        Optional plainPassword As String = Nothing) As Task(Of (Success As Boolean, Message As String))

        Dim connectionString As String
        Try
            connectionString = BuildConnectionString(settings, plainPassword, connectTimeoutSeconds:=5)
        Catch ex As Exception
            Return (False, ex.Message)
        End Try

        Try
            Using connection As New SqlConnection(connectionString)
                Await connection.OpenAsync()
            End Using

            Return (True, "เชื่อมต่อฐานข้อมูลสำเร็จ")

        Catch ex As SqlException
            Select Case ex.Number
                Case 4060
                    Return (False, "เชื่อมต่อ SQL Server ได้ แต่ไม่พบฐานข้อมูลที่ระบุ (Error 4060) กรุณาสร้างฐานข้อมูลด้วยสคริปต์ก่อน")
                Case 18456
                    Return (False, "เข้าสู่ระบบไม่สำเร็จ (Error 18456) กรุณาตรวจสอบสิทธิ์การเข้าใช้งานหรือชื่อผู้ใช้/รหัสผ่าน")
                Case 53, -1, 2, 26
                    Return (False, $"ไม่พบ SQL Server หรือไม่สามารถเชื่อมต่อได้ (Error {ex.Number}) กรุณาตรวจสอบชื่อ Server/Instance และสถานะบริการ SQL Server")
                Case Else
                    Return (False, $"เชื่อมต่อฐานข้อมูลไม่สำเร็จ (SQL Error {ex.Number}) กรุณาตรวจสอบการตั้งค่าและเครือข่าย")
            End Select

        Catch ex As Exception
            Return (False, "เชื่อมต่อฐานข้อมูลไม่สำเร็จ กรุณาตรวจสอบการตั้งค่าและสถานะ SQL Server")
        End Try
    End Function

    Public Shared Sub ValidateServerName(server As String)
        If String.IsNullOrWhiteSpace(server) Then
            Throw New ArgumentException("กรุณากรอกชื่อ SQL Server / Instance")
        End If

        If server.IndexOfAny({";"c, ChrW(10), ChrW(13), ChrW(0)}) >= 0 Then
            Throw New ArgumentException("ชื่อ SQL Server / Instance มีอักขระที่ไม่อนุญาต")
        End If
    End Sub

    Public Shared Sub ValidateDatabaseName(databaseName As String)
        If String.IsNullOrWhiteSpace(databaseName) Then
            Throw New ArgumentException("กรุณากรอกชื่อฐานข้อมูล")
        End If

        Dim trimmed As String = databaseName.Trim()
        If trimmed.Length > 128 Then
            Throw New ArgumentException("ชื่อฐานข้อมูลต้องมีความยาวไม่เกิน 128 ตัวอักษร")
        End If

        If Not DatabaseNamePattern.IsMatch(trimmed) Then
            Throw New ArgumentException(
                "ชื่อฐานข้อมูลไม่ถูกต้อง อนุญาตเฉพาะตัวอักษรภาษาอังกฤษ ตัวเลข ช่องว่าง ขีดล่าง (_) ขีดกลาง (-) และจุด (.) และต้องขึ้นต้นด้วยตัวอักษร ตัวเลข หรือขีดล่าง")
        End If
    End Sub

    Public Shared Function QuoteSqlIdentifier(identifier As String) As String
        Return "[" & identifier.Replace("]", "]]") & "]"
    End Function

    Public Shared Function EscapeSqlStringLiteral(value As String) As String
        Return value.Replace("'", "''")
    End Function

    Public Shared Function GenerateSetupScript(databaseName As String) As String
        ValidateDatabaseName(databaseName)

        Dim cleanName As String = databaseName.Trim()
        Dim quotedDb As String = QuoteSqlIdentifier(cleanName)
        Dim literalDb As String = EscapeSqlStringLiteral(cleanName)

        Dim sb As New StringBuilder()
        sb.AppendLine("-- สคริปต์สำหรับคัดลอกไปรันใน SQL Server Management Studio (SSMS) เท่านั้น")
        sb.AppendLine("-- หมายเหตุ: คำสั่ง GO เป็นคำสั่งของ SSMS ไม่ใช่คำสั่งสำหรับ SqlCommand")
        sb.AppendLine()
        sb.AppendLine($"IF DB_ID(N'{literalDb}') IS NULL")
        sb.AppendLine("BEGIN")
        sb.AppendLine($"    CREATE DATABASE {quotedDb};")
        sb.AppendLine("END;")
        sb.AppendLine("GO")
        sb.AppendLine()
        sb.AppendLine($"USE {quotedDb};")
        sb.AppendLine("GO")
        sb.AppendLine()
        sb.AppendLine("IF OBJECT_ID(N'dbo.RepairReports', N'U') IS NULL")
        sb.AppendLine("BEGIN")
        sb.AppendLine("    CREATE TABLE dbo.RepairReports")
        sb.AppendLine("    (")
        sb.AppendLine("        RepairReportId  INT IDENTITY(1,1) NOT NULL,")
        sb.AppendLine("        ReportDate      DATE              NOT NULL,")
        sb.AppendLine("        ReportTime      TIME(0)           NOT NULL,")
        sb.AppendLine("        Department      NVARCHAR(100)     NOT NULL,")
        sb.AppendLine("        Machine         NVARCHAR(100)     NOT NULL,")
        sb.AppendLine("        Symptom         NVARCHAR(1000)    NOT NULL,")
        sb.AppendLine("        DurationMinutes INT               NOT NULL,")
        sb.AppendLine("        Resolution      NVARCHAR(1000)    NOT NULL,")
        sb.AppendLine("        Status          NVARCHAR(50)      NOT NULL CONSTRAINT DF_RepairReports_Status DEFAULT (N'รับแจ้ง'),")
        sb.AppendLine("        CreatedAt       DATETIME2(0)      NOT NULL CONSTRAINT DF_RepairReports_CreatedAt DEFAULT (SYSDATETIME()),")
        sb.AppendLine("        CONSTRAINT PK_RepairReports PRIMARY KEY CLUSTERED (RepairReportId),")
        sb.AppendLine("        CONSTRAINT CK_RepairReports_DurationMinutes CHECK (DurationMinutes >= 0 AND DurationMinutes <= 1440),")
        sb.AppendLine("        CONSTRAINT CK_RepairReports_Status CHECK (Status IN (N'รับแจ้ง', N'ตรวจสอบ', N'รอซ่อม', N'กำลังซ่อม', N'เสร็จสิ้น'))")
        sb.AppendLine("    );")
        sb.AppendLine("END;")
        sb.AppendLine("GO")
        sb.AppendLine()
        sb.AppendLine("IF COL_LENGTH(N'dbo.RepairReports', N'Status') IS NULL")
        sb.AppendLine("BEGIN")
        sb.AppendLine("    ALTER TABLE dbo.RepairReports")
        sb.AppendLine("        ADD Status NVARCHAR(50) NOT NULL CONSTRAINT DF_RepairReports_Status DEFAULT (N'รับแจ้ง');")
        sb.AppendLine("END;")
        sb.AppendLine("GO")
        sb.AppendLine()
        sb.AppendLine("IF NOT EXISTS (")
        sb.AppendLine("    SELECT 1 FROM sys.check_constraints")
        sb.AppendLine("    WHERE name = N'CK_RepairReports_Status'")
        sb.AppendLine("      AND parent_object_id = OBJECT_ID(N'dbo.RepairReports')")
        sb.AppendLine(")")
        sb.AppendLine("BEGIN")
        sb.AppendLine("    ALTER TABLE dbo.RepairReports")
        sb.AppendLine("        ADD CONSTRAINT CK_RepairReports_Status")
        sb.AppendLine("            CHECK (Status IN (N'รับแจ้ง', N'ตรวจสอบ', N'รอซ่อม', N'กำลังซ่อม', N'เสร็จสิ้น'));")
        sb.AppendLine("END;")
        sb.AppendLine("GO")
        sb.AppendLine()
        sb.AppendLine("IF NOT EXISTS (")
        sb.AppendLine("    SELECT 1")
        sb.AppendLine("    FROM sys.indexes")
        sb.AppendLine("    WHERE name = N'IX_RepairReports_ReportDate'")
        sb.AppendLine("      AND object_id = OBJECT_ID(N'dbo.RepairReports')")
        sb.AppendLine(")")
        sb.AppendLine("BEGIN")
        sb.AppendLine("    CREATE NONCLUSTERED INDEX IX_RepairReports_ReportDate")
        sb.AppendLine("        ON dbo.RepairReports (ReportDate, ReportTime, RepairReportId);")
        sb.AppendLine("END;")
        sb.AppendLine("GO")
        sb.AppendLine()
        sb.AppendLine("IF OBJECT_ID(N'dbo.Departments', N'U') IS NULL")
        sb.AppendLine("BEGIN")
        sb.AppendLine("    CREATE TABLE dbo.Departments")
        sb.AppendLine("    (")
        sb.AppendLine("        DepartmentId   INT IDENTITY(1,1) NOT NULL,")
        sb.AppendLine("        DepartmentName NVARCHAR(100)     NOT NULL,")
        sb.AppendLine("        CONSTRAINT PK_Departments PRIMARY KEY CLUSTERED (DepartmentId),")
        sb.AppendLine("        CONSTRAINT UQ_Departments_DepartmentName UNIQUE (DepartmentName)")
        sb.AppendLine("    );")
        sb.AppendLine("END;")
        sb.AppendLine("GO")
        sb.AppendLine()
        sb.AppendLine("IF OBJECT_ID(N'dbo.Machines', N'U') IS NULL")
        sb.AppendLine("BEGIN")
        sb.AppendLine("    CREATE TABLE dbo.Machines")
        sb.AppendLine("    (")
        sb.AppendLine("        MachineId    INT IDENTITY(1,1) NOT NULL,")
        sb.AppendLine("        DepartmentId INT               NOT NULL,")
        sb.AppendLine("        MachineName  NVARCHAR(100)     NOT NULL,")
        sb.AppendLine("        CONSTRAINT PK_Machines PRIMARY KEY CLUSTERED (MachineId),")
        sb.AppendLine("        CONSTRAINT FK_Machines_Departments FOREIGN KEY (DepartmentId)")
        sb.AppendLine("            REFERENCES dbo.Departments (DepartmentId) ON DELETE CASCADE,")
        sb.AppendLine("        CONSTRAINT UQ_Machines_DepartmentId_MachineName UNIQUE (DepartmentId, MachineName)")
        sb.AppendLine("    );")
        sb.AppendLine("END;")
        sb.AppendLine("GO")
        sb.AppendLine()
        sb.AppendLine("IF OBJECT_ID(N'dbo.RepairStatuses', N'U') IS NULL")
        sb.AppendLine("BEGIN")
        sb.AppendLine("    CREATE TABLE dbo.RepairStatuses")
        sb.AppendLine("    (")
        sb.AppendLine("        StatusId   INT IDENTITY(1,1) NOT NULL,")
        sb.AppendLine("        StatusName NVARCHAR(50)      NOT NULL,")
        sb.AppendLine("        SortOrder  INT               NOT NULL CONSTRAINT DF_RepairStatuses_SortOrder DEFAULT (0),")
        sb.AppendLine("        CONSTRAINT PK_RepairStatuses PRIMARY KEY CLUSTERED (StatusId),")
        sb.AppendLine("        CONSTRAINT UQ_RepairStatuses_StatusName UNIQUE (StatusName)")
        sb.AppendLine("    );")
        sb.AppendLine("END;")
        sb.AppendLine("GO")
        sb.AppendLine()
        sb.AppendLine("IF NOT EXISTS (SELECT 1 FROM dbo.RepairStatuses WHERE StatusName = N'รับแจ้ง')")
        sb.AppendLine("    INSERT INTO dbo.RepairStatuses (StatusName, SortOrder) VALUES (N'รับแจ้ง', 1);")
        sb.AppendLine("IF NOT EXISTS (SELECT 1 FROM dbo.RepairStatuses WHERE StatusName = N'ตรวจสอบ')")
        sb.AppendLine("    INSERT INTO dbo.RepairStatuses (StatusName, SortOrder) VALUES (N'ตรวจสอบ', 2);")
        sb.AppendLine("IF NOT EXISTS (SELECT 1 FROM dbo.RepairStatuses WHERE StatusName = N'รอซ่อม')")
        sb.AppendLine("    INSERT INTO dbo.RepairStatuses (StatusName, SortOrder) VALUES (N'รอซ่อม', 3);")
        sb.AppendLine("IF NOT EXISTS (SELECT 1 FROM dbo.RepairStatuses WHERE StatusName = N'กำลังซ่อม')")
        sb.AppendLine("    INSERT INTO dbo.RepairStatuses (StatusName, SortOrder) VALUES (N'กำลังซ่อม', 4);")
        sb.AppendLine("IF NOT EXISTS (SELECT 1 FROM dbo.RepairStatuses WHERE StatusName = N'เสร็จสิ้น')")
        sb.AppendLine("    INSERT INTO dbo.RepairStatuses (StatusName, SortOrder) VALUES (N'เสร็จสิ้น', 5);")
        sb.AppendLine("GO")

        Return sb.ToString()
    End Function

    Public Shared Function GenerateSupabaseSetupScript() As String
        Dim sb As New StringBuilder()
        sb.AppendLine("-- สคริปต์ PostgreSQL สำหรับนำไปวางใน Supabase → SQL Editor แล้วกด Run")
        sb.AppendLine("-- ใช้สร้างตารางทั้ง 4 ตารางและเพิ่มสถานะเริ่มต้น 5 ค่า")
        sb.AppendLine()
        sb.AppendLine("CREATE TABLE IF NOT EXISTS public.repair_reports (")
        sb.AppendLine("    repair_report_id INT GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,")
        sb.AppendLine("    report_date      DATE NOT NULL,")
        sb.AppendLine("    report_time      TIME NOT NULL,")
        sb.AppendLine("    department       VARCHAR(100) NOT NULL,")
        sb.AppendLine("    machine          VARCHAR(100) NOT NULL,")
        sb.AppendLine("    symptom          VARCHAR(1000) NOT NULL,")
        sb.AppendLine("    duration_minutes INT NOT NULL CHECK (duration_minutes >= 0 AND duration_minutes <= 1440),")
        sb.AppendLine("    resolution       VARCHAR(1000) NOT NULL,")
        sb.AppendLine("    status           VARCHAR(50) NOT NULL DEFAULT 'รับแจ้ง'")
        sb.AppendLine("                     CHECK (status IN ('รับแจ้ง', 'ตรวจสอบ', 'รอซ่อม', 'กำลังซ่อม', 'เสร็จสิ้น')),")
        sb.AppendLine("    created_at       TIMESTAMPTZ NOT NULL DEFAULT NOW()")
        sb.AppendLine(");")
        sb.AppendLine()
        sb.AppendLine("CREATE INDEX IF NOT EXISTS ix_repair_reports_report_date")
        sb.AppendLine("    ON public.repair_reports (report_date, report_time, repair_report_id);")
        sb.AppendLine()
        sb.AppendLine("CREATE TABLE IF NOT EXISTS public.departments (")
        sb.AppendLine("    department_id   INT GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,")
        sb.AppendLine("    department_name VARCHAR(100) NOT NULL UNIQUE")
        sb.AppendLine(");")
        sb.AppendLine()
        sb.AppendLine("CREATE TABLE IF NOT EXISTS public.machines (")
        sb.AppendLine("    machine_id    INT GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,")
        sb.AppendLine("    department_id INT NOT NULL REFERENCES public.departments (department_id) ON DELETE CASCADE,")
        sb.AppendLine("    machine_name  VARCHAR(100) NOT NULL,")
        sb.AppendLine("    UNIQUE (department_id, machine_name)")
        sb.AppendLine(");")
        sb.AppendLine()
        sb.AppendLine("CREATE TABLE IF NOT EXISTS public.repair_statuses (")
        sb.AppendLine("    status_id   INT GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,")
        sb.AppendLine("    status_name VARCHAR(50) NOT NULL UNIQUE,")
        sb.AppendLine("    sort_order  INT NOT NULL DEFAULT 0")
        sb.AppendLine(");")
        sb.AppendLine()
        sb.AppendLine("INSERT INTO public.repair_statuses (status_name, sort_order) VALUES")
        sb.AppendLine("    ('รับแจ้ง', 1),")
        sb.AppendLine("    ('ตรวจสอบ', 2),")
        sb.AppendLine("    ('รอซ่อม', 3),")
        sb.AppendLine("    ('กำลังซ่อม', 4),")
        sb.AppendLine("    ('เสร็จสิ้น', 5)")
        sb.AppendLine("ON CONFLICT (status_name) DO NOTHING;")
        sb.AppendLine()
        sb.AppendLine("-- กำหนดสิทธิ์ให้ role anon เข้าถึงตารางและ sequence ผ่าน REST API (Publishable / anon key)")
        sb.AppendLine("GRANT USAGE ON SCHEMA public TO anon;")
        sb.AppendLine("GRANT SELECT, INSERT, UPDATE, DELETE ON TABLE")
        sb.AppendLine("    public.repair_reports,")
        sb.AppendLine("    public.departments,")
        sb.AppendLine("    public.machines,")
        sb.AppendLine("    public.repair_statuses")
        sb.AppendLine("TO anon;")
        sb.AppendLine("GRANT USAGE, SELECT ON ALL SEQUENCES IN SCHEMA public TO anon;")
        sb.AppendLine()
        sb.AppendLine("-- เปิด Row Level Security (RLS) และสร้าง Policy สำหรับใช้งานผ่านโปรแกรม")
        sb.AppendLine("ALTER TABLE public.repair_reports ENABLE ROW LEVEL SECURITY;")
        sb.AppendLine("ALTER TABLE public.departments ENABLE ROW LEVEL SECURITY;")
        sb.AppendLine("ALTER TABLE public.machines ENABLE ROW LEVEL SECURITY;")
        sb.AppendLine("ALTER TABLE public.repair_statuses ENABLE ROW LEVEL SECURITY;")
        sb.AppendLine()
        sb.AppendLine("DROP POLICY IF EXISTS ""allow_anon_all_repair_reports"" ON public.repair_reports;")
        sb.AppendLine("CREATE POLICY ""allow_anon_all_repair_reports""")
        sb.AppendLine("    ON public.repair_reports FOR ALL TO anon USING (true) WITH CHECK (true);")
        sb.AppendLine()
        sb.AppendLine("DROP POLICY IF EXISTS ""allow_anon_all_departments"" ON public.departments;")
        sb.AppendLine("CREATE POLICY ""allow_anon_all_departments""")
        sb.AppendLine("    ON public.departments FOR ALL TO anon USING (true) WITH CHECK (true);")
        sb.AppendLine()
        sb.AppendLine("DROP POLICY IF EXISTS ""allow_anon_all_machines"" ON public.machines;")
        sb.AppendLine("CREATE POLICY ""allow_anon_all_machines""")
        sb.AppendLine("    ON public.machines FOR ALL TO anon USING (true) WITH CHECK (true);")
        sb.AppendLine()
        sb.AppendLine("DROP POLICY IF EXISTS ""allow_anon_read_statuses"" ON public.repair_statuses;")
        sb.AppendLine("CREATE POLICY ""allow_anon_read_statuses""")
        sb.AppendLine("    ON public.repair_statuses FOR SELECT TO anon USING (true);")
        sb.AppendLine()
        sb.AppendLine("-- หมายเหตุ: หากนำไปใช้งานจริงกับหลายองค์กร แนะนำให้ปรับ Policy ให้ผูกกับ Supabase Auth หรือแยก Project ของแต่ละองค์กร")
        Return sb.ToString()
    End Function

End Class

