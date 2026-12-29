Public Interface IRepairReportRepository
    Function GetByDate(reportDate As Date) As List(Of RepairReport)
    Function GetByDateRange(
        startDate As Date?,
        endDate As Date?,
        Optional department As String = Nothing,
        Optional status As String = Nothing) As List(Of RepairReport)
    Sub Add(report As RepairReport)
    Sub Update(report As RepairReport)
    Sub Delete(repairReportId As Integer)
End Interface

Public Interface IMasterDataRepository
    Function GetDepartments() As List(Of String)
    Function GetMachinesByDepartment(departmentName As String) As List(Of String)
    Function GetAllMachinesByDepartment() As Dictionary(Of String, List(Of String))
    Function GetStatuses() As List(Of String)
    Sub AddDepartment(departmentName As String)
    Sub DeleteDepartment(departmentName As String)
    Sub AddMachine(departmentName As String, machineName As String)
    Sub DeleteMachine(departmentName As String, machineName As String)
End Interface

