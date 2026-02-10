@echo off
echo Creating database migration...
cd UI
dotnet ef migrations add InitialCreate --project ..\DAL
echo.
echo Updating database...
dotnet ef database update
echo.
echo Done! Press any key to exit...
pause
