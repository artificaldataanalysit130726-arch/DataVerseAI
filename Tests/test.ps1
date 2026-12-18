$ErrorActionPreference="Stop"
Add-Type -Path @("$PWD/Assets/OrderSeries.cs","$PWD/Tests/Check.cs")
[Check]::Run("$PWD/Assets/Resources/Orders.csv")

