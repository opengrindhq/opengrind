# Runs every measurement, one process each (so each model's memory is its own), and writes one log.
#   powershell -File run-all.ps1 [-Bin C:\vbbin] [-Log C:\vblogs\cpu.txt] [-Extra '--ep dml']
param([string]$Bin = 'C:\vbbin', [string]$Log = 'C:\vblogs\run.txt', [string]$Extra = '', [string[]]$Commands = @('vad', 'turn', 'eou', 'tdt', 'tts', 'aec', 'audio'))
New-Item -ItemType Directory -Force (Split-Path $Log) | Out-Null
Remove-Item $Log -ErrorAction SilentlyContinue
foreach ($c in $Commands) {
  $argsList = @($c) + ($Extra -split ' ' | Where-Object { $_ })
  & "$Bin\VoiceBench.exe" @argsList 2>&1 | Tee-Object -FilePath $Log -Append
}
