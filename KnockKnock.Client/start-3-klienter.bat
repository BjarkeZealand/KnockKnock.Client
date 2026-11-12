@echo off
rem Starter tre Knock Knock-klienter i hver sit vindue.
rem Laeg filen i mappen KnockKnock.Client (ved siden af KnockKnock.Client.csproj),
rem start serveren, og dobbeltklik derefter paa denne fil.

cd /d "%~dp0"
dotnet build
if errorlevel 1 (
    echo Bygningen fejlede.
    pause
    exit /b 1
)

rem "cmd /k" holder vinduet aabent, efter at klienten er stoppet,
rem saa pointen eller en fejlbesked kan laeses. Luk vinduet med krydset eller "exit".
start "Klient 1" cmd /k dotnet run --no-build
start "Klient 2" cmd /k dotnet run --no-build
start "Klient 3" cmd /k dotnet run --no-build
