#!/bin/bash
# Drive the OpenGrind Windows 11 build VM from the Mac, headless, over SSH.
# Usage: win.sh <command> [args]   (see `win.sh help`)
set -euo pipefail
HERE="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
# shellcheck source=lib.sh
source "$HERE/lib.sh"

usage() {
  cat <<EOF
win.sh start                      boot the VM headless and wait for SSH
win.sh stop                       shut Windows down cleanly
win.sh status                     is QEMU running, does SSH answer, is the desktop up
win.sh ssh [cmd...]               a shell (cmd.exe) in the VM, or run one command
win.sh push <dir>...              copy repo folders to $VM_ROOT_WIN\\<same relative path>
win.sh build <project> [args]     dotnet build a repo-relative project in the VM
win.sh test <project> [args]      dotnet test a repo-relative project in the VM
win.sh run-ui <exe> [args]        start a GUI program on the desktop, wait for it to exit
                                  (RUN_UI_TIMEOUT seconds, default 300; exit 124 on timeout;
                                  RUN_UI_ENV='NAME=value NAME=value' sets environment variables for it)
win.sh pull <remote> <local>      copy a file back (repo-relative or C:\\... path)
win.sh screen <out.png>           picture of the whole Windows screen
VM_DIR=$VM_DIR
EOF
}

repo_root() { git -C "$PWD" rev-parse --show-toplevel 2>/dev/null || git -C "$HERE" rev-parse --show-toplevel; }

cmd_start() {
  if vm_running; then log "already running"; else
    [[ -f "$VM_DIR/disk.qcow2" ]] || die "no VM yet; run create.sh"
    log "booting"
    # shellcheck disable=SC2046
    if [[ "$OG_VM_AUDIO" == coreaudio ]]; then
      (nohup $(qemu_cmd) >"$VM_DIR/qemu.log" 2>&1 </dev/null &)
      sleep 2
    else
      $(qemu_cmd)
    fi
  fi
  wait_ssh "${START_TIMEOUT:-600}" || die "SSH did not answer"
  # The desktop session comes up a little after sshd.
  local t=0
  until vm_ssh "tasklist /fi \"imagename eq explorer.exe\" /fo csv /nh" 2>/dev/null | grep -qi explorer; do
    (( t >= 180 )) && { log "warning: no desktop session yet"; break; }
    sleep 5; t=$((t + 5))
  done
  log "ready: ssh on 127.0.0.1:$SSH_PORT"
}

cmd_stop() {
  vm_running || { log "not running"; return 0; }
  local pid; pid=$(cat "$PIDFILE")
  log "shutting down"
  vm_ssh "shutdown /s /t 0 /f" >/dev/null 2>&1 || monitor system_powerdown
  local t=0
  while kill -0 "$pid" 2>/dev/null; do
    if (( t == 120 )); then log "still up; sending ACPI power button"; monitor system_powerdown; fi
    if (( t >= 300 )); then log "forcing QEMU to quit"; monitor quit; sleep 3; break; fi
    sleep 2; t=$((t + 2))
  done
  rm -f "$PIDFILE"
  log "stopped"
}

cmd_status() {
  if vm_running; then echo "qemu: running (pid $(cat "$PIDFILE"))"; else echo "qemu: stopped"; return 0; fi
  if ssh_ready; then echo "ssh: ok (127.0.0.1:$SSH_PORT, shell cmd.exe)"; else echo "ssh: not answering"; return 0; fi
  if vm_ssh "tasklist /fi \"imagename eq explorer.exe\" /fo csv /nh" 2>/dev/null | grep -qi explorer; then
    echo "desktop: logged on as dev"
  else
    echo "desktop: no session"
  fi
}

cmd_ssh() {
  if (( $# == 0 )); then ssh -t "${SSH_OPTS[@]/BatchMode=yes/BatchMode=no}" dev@127.0.0.1; else vm_ssh "$*"; fi
}

cmd_push() {
  (( $# > 0 )) || die "push <dir>..."
  local root rel=() d abs
  root=$(repo_root)
  for d in "$@"; do
    abs=$(cd "$d" && pwd -P) || die "no such folder: $d"
    [[ "$abs" == "$root" || "$abs" == "$root"/* ]] || die "$d is outside the repo"
    rel+=("${abs#"$root"/}")
  done
  log "pushing ${rel[*]} -> $VM_ROOT_WIN"
  COPYFILE_DISABLE=1 tar --no-mac-metadata --exclude bin --exclude obj --exclude .vs --exclude '.DS_Store' \
    -cf - -C "$root" "${rel[@]}" |
    vm_ssh "(if exist $VM_ROOT_WIN\\.vm\\stage rmdir /s /q $VM_ROOT_WIN\\.vm\\stage) & mkdir $VM_ROOT_WIN\\.vm\\stage && tar -xf - -C $VM_ROOT_FWD/.vm/stage"
  # Mirror each pushed folder, so files deleted on the Mac go in the VM too; build output (bin, obj) stays for fast builds.
  local r w
  for r in "${rel[@]}"; do
    w=${r//\//\\}
    vm_ssh "robocopy $VM_ROOT_WIN\\.vm\\stage\\$w $VM_ROOT_WIN\\$w /MIR /XD bin obj /NFL /NDL /NJH /NJS /NP >nul & if errorlevel 8 (exit 1) else (exit 0)" \
      || die "mirroring $r into the VM failed"
  done
}

cmd_dotnet() {
  local verb=$1 project=$2; shift 2
  vm_ssh "cd /d $VM_ROOT_WIN && dotnet $verb $(win_path "$project") $*"
}

cmd_run_ui() {
  (( $# > 0 )) || die "run-ui <exe> [args]"
  local exe; exe=$(win_path "$1"); shift
  local args="$*" timeout="${RUN_UI_TIMEOUT:-300}" envpairs="${RUN_UI_ENV:-}" script
  script=$(mktemp -t og-run-ui).ps1
  cat > "$script" <<EOF
\$ErrorActionPreference = 'Stop'
\$exe = $(ps_quote "$exe")
\$argline = $(ps_quote "$args")
\$envpairs = $(ps_quote "$envpairs")
\$timeout = $timeout
\$dir = '$VM_ROOT_WIN\.vm\run'
New-Item -ItemType Directory -Force \$dir | Out-Null
Remove-Item "\$dir\exit.txt", "\$dir\error.txt" -ErrorAction SilentlyContinue
if (-not (Test-Path \$exe)) { Write-Error "no such program: \$exe" }
# job.ps1 runs inside the desktop session (task logon type Interactive), so the window shows on screen.
@{ exe = \$exe; args = \$argline; env = \$envpairs } | ConvertTo-Json | Set-Content "\$dir\job.json"
@'
\$dir = '$VM_ROOT_WIN\.vm\run'
try {
  \$job = Get-Content "\$dir\job.json" -Raw | ConvertFrom-Json
  foreach (\$pair in (\$job.env -split ' ')) { if (\$pair -match '=') { \$k, \$v = \$pair -split '=', 2; [Environment]::SetEnvironmentVariable(\$k, \$v, 'Process') } }
  \$a = @{ FilePath = \$job.exe; WorkingDirectory = (Split-Path \$job.exe); PassThru = \$true; Wait = \$true }
  if (\$job.args) { \$a.ArgumentList = \$job.args }
  \$p = Start-Process @a
  Set-Content "\$dir\exit.txt" \$p.ExitCode
} catch {
  Set-Content "\$dir\error.txt" \$_.ToString()
  Set-Content "\$dir\exit.txt" 1
}
'@ | Set-Content "\$dir\job.ps1"
\$action = New-ScheduledTaskAction -Execute 'powershell.exe' -Argument "-NoProfile -WindowStyle Hidden -ExecutionPolicy Bypass -File \$dir\job.ps1"
\$principal = New-ScheduledTaskPrincipal -UserId 'dev' -LogonType Interactive -RunLevel Highest
\$settings = New-ScheduledTaskSettingsSet -AllowStartIfOnBatteries -DontStopIfGoingOnBatteries -ExecutionTimeLimit (New-TimeSpan -Seconds (\$timeout + 60))
Register-ScheduledTask -TaskName '$RUN_TASK' -Action \$action -Principal \$principal -Settings \$settings -Force | Out-Null
Start-ScheduledTask -TaskName '$RUN_TASK'
\$sw = [Diagnostics.Stopwatch]::StartNew()
while (-not (Test-Path "\$dir\exit.txt")) {
  if (\$sw.Elapsed.TotalSeconds -gt \$timeout) {
    Stop-ScheduledTask -TaskName '$RUN_TASK'
    Get-Process | Where-Object { \$_.Path -eq \$exe } | Stop-Process -Force
    Write-Output "timed out after \$timeout s"
    exit 124
  }
  Start-Sleep -Milliseconds 500
}
if (Test-Path "\$dir\error.txt") { Get-Content "\$dir\error.txt" }
\$code = [int](Get-Content "\$dir\exit.txt" | Select-Object -First 1)
Write-Output ("exit code {0} after {1:N1} s" -f \$code, \$sw.Elapsed.TotalSeconds)
exit \$code
EOF
  local rc=0
  ps_run "$script" || rc=$?
  rm -f "$script"
  return $rc
}

cmd_pull() {
  (( $# == 2 )) || die "pull <remote path> <local path>"
  local remote; remote=$(win_path "$1")
  scp "${SCP_OPTS[@]}" "dev@127.0.0.1:${remote//\\//}" "$2"
}

cmd_screen() {
  (( $# == 1 )) || die "screen <out.png>"
  local out ppm
  out="$(cd "$(dirname "$1")" && pwd)/$(basename "$1")"
  ppm="$VM_DIR/screen-$$.ppm"
  rm -f "$ppm"
  monitor "screendump $ppm"
  local t=0
  until [[ -s "$ppm" ]]; do (( t >= 20 )) && die "screendump failed"; sleep 0.5; t=$((t + 1)); done
  sleep 0.5
  sips -s format png "$ppm" --out "$out" >/dev/null
  rm -f "$ppm"
  echo "$out"
}

cmd=${1:-help}; shift || true
case "$cmd" in
  start) cmd_start ;;
  stop) cmd_stop ;;
  status) cmd_status ;;
  ssh) cmd_ssh "$@" ;;
  push) cmd_push "$@" ;;
  build) (( $# > 0 )) || die "build <project> [args]"; cmd_dotnet build "$@" ;;
  # dotnet test must start in windows\ (its global.json picks Microsoft.Testing.Platform).
  test) (( $# > 0 )) || die "test <project> [args]"
        tp=$(win_path "$1"); shift
        vm_ssh "cd /d $VM_ROOT_WIN\\windows && dotnet test --project $tp $*" ;;
  run-ui) cmd_run_ui "$@" ;;
  pull) cmd_pull "$@" ;;
  screen) cmd_screen "$@" ;;
  help|-h|--help) usage ;;
  *) usage; exit 2 ;;
esac
