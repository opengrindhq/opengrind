# Shared by create.sh and win.sh. Sourced, not run.
VM_DIR="${VM_DIR:-$HOME/VMs/opengrind-win11}"
QEMU="${QEMU:-/opt/homebrew/bin/qemu-system-aarch64}"
QEMU_IMG="${QEMU_IMG:-/opt/homebrew/bin/qemu-img}"
QEMU_SHARE="${QEMU_SHARE:-/opt/homebrew/share/qemu}"
SSH_PORT="${SSH_PORT:-2222}"
VM_CPUS="${VM_CPUS:-8}"       # several lanes build at once
VM_MEM="${VM_MEM:-12288}"     # MB
SCREEN_W="${SCREEN_W:-1920}"   # desktop size; virtio-gpu offers it to Windows as the preferred mode
SCREEN_H="${SCREEN_H:-1200}"
# Sound: an Intel HDA controller (Windows has its driver built in). The speaker goes to the Mac's speakers
# (coreaudio); the microphone hears silence (`none`), so QEMU never asks macOS for microphone access.
# OG_VM_AUDIO=wav writes what Windows plays to $VM_DIR/audio-out.wav instead (to check it); off removes the device.
OG_VM_AUDIO="${OG_VM_AUDIO:-coreaudio}"
OG_LANE="${OG_LANE:-}"       # lanes working at once each get their own folder and task: C:\og-<lane>
VM_ROOT_WIN="C:\\og${OG_LANE:+-$OG_LANE}"   # repo folders land here, same relative layout
VM_ROOT_FWD="C:/og${OG_LANE:+-$OG_LANE}"
RUN_TASK="og-run-ui${OG_LANE:+-$OG_LANE}"

KEY="$VM_DIR/id_ed25519"
MON="$VM_DIR/monitor.sock"
PIDFILE="$VM_DIR/qemu.pid"

SSH_OPTS=(-i "$KEY" -p "$SSH_PORT" -o BatchMode=yes -o ConnectTimeout=5
  -o StrictHostKeyChecking=accept-new -o UserKnownHostsFile="$VM_DIR/known_hosts"
  -o ServerAliveInterval=15 -o LogLevel=ERROR)
SCP_OPTS=(-i "$KEY" -P "$SSH_PORT" -o BatchMode=yes -o ConnectTimeout=5
  -o StrictHostKeyChecking=accept-new -o UserKnownHostsFile="$VM_DIR/known_hosts" -o LogLevel=ERROR)

die() { echo "error: $*" >&2; exit 1; }
log() { echo "[$(date +%H:%M:%S)] $*" >&2; }

# The sound device's QEMU arguments, one per line (none when OG_VM_AUDIO=off).
audio_args() {
  case "$OG_VM_AUDIO" in
    off) return ;;
    wav) printf '%s\n' -audiodev "wav,id=snd0,path=$VM_DIR/audio-out.wav" ;;
    *)   printf '%s\n' -audiodev "$OG_VM_AUDIO,id=snd0" ;;
  esac
  printf '%s\n' -audiodev none,id=snd1 -device intel-hda,id=hda0 \
    -device hda-output,bus=hda0.0,audiodev=snd0 -device hda-micro,bus=hda0.0,audiodev=snd1
}

# QEMU command line; extra arguments (install media) are appended.
qemu_cmd() {
  local audio daemon="-daemonize"
  audio=$(audio_args | tr '\n' ' ')
  # CoreAudio can't be set up before QEMU forks into the background (it crashes), so win.sh start backgrounds QEMU itself.
  [[ "$OG_VM_AUDIO" == coreaudio ]] && daemon=""
  echo "$QEMU" -name opengrind-win11 \
    -machine virt,highmem=on -accel hvf -cpu host -smp "$VM_CPUS" -m "$VM_MEM" \
    -drive "if=pflash,format=raw,readonly=on,file=$QEMU_SHARE/edk2-aarch64-code.fd" \
    -drive "if=pflash,format=raw,file=$VM_DIR/efivars.fd" \
    -device "virtio-gpu-pci,xres=$SCREEN_W,yres=$SCREEN_H" \
    -device qemu-xhci,id=xhci -device usb-kbd,bus=xhci.0 -device usb-tablet,bus=xhci.0 \
    -drive "if=none,id=disk0,format=qcow2,file=$VM_DIR/disk.qcow2,discard=unmap" \
    -device nvme,drive=disk0,serial=opengrind0,bootindex=1 \
    -netdev "user,id=net0,hostfwd=tcp:127.0.0.1:$SSH_PORT-:22" \
    -device virtio-net-pci,netdev=net0 \
    $audio \
    -rtc base=utc \
    -display none -monitor "unix:$MON,server,nowait" \
    $daemon -pidfile "$PIDFILE" "$@"
}

vm_running() { [[ -f "$PIDFILE" ]] && kill -0 "$(cat "$PIDFILE")" 2>/dev/null; }

# Send one human-monitor command to QEMU.
monitor() {
  vm_running || die "VM is not running"
  printf '%s\n' "$*" | nc -U -w 2 "$MON" >/dev/null 2>&1 || true
}

vm_ssh() { ssh "${SSH_OPTS[@]}" dev@127.0.0.1 "$@"; }

ssh_ready() { vm_ssh "echo ok" 2>/dev/null | grep -q ok; }

# wait_ssh <seconds>
wait_ssh() {
  local limit=$1 t=0
  until ssh_ready; do
    vm_running || die "QEMU exited while waiting for SSH"
    (( t >= limit )) && return 1
    sleep 10; t=$((t + 10))
  done
}

# Run a local PowerShell script in the VM: ps_run <file> [args...]
ps_run() {
  local file=$1; shift
  local name="job-$$-$RANDOM.ps1"
  vm_ssh "if not exist $VM_ROOT_WIN\\.vm mkdir $VM_ROOT_WIN\\.vm" >/dev/null
  scp "${SCP_OPTS[@]}" "$file" "dev@127.0.0.1:$VM_ROOT_FWD/.vm/$name" >/dev/null
  local rc=0
  vm_ssh "powershell -NoProfile -NonInteractive -ExecutionPolicy Bypass -File $VM_ROOT_WIN\\.vm\\$name $*" || rc=$?
  vm_ssh "del /q $VM_ROOT_WIN\\.vm\\$name" >/dev/null 2>&1 || true
  return $rc
}

# Repo-relative path (forward slashes) or a Windows path -> Windows path.
win_path() {
  local p=$1
  if [[ "$p" == [A-Za-z]:* ]]; then echo "${p//\//\\}"; else echo "$VM_ROOT_WIN\\${p//\//\\}"; fi
}

# Quote a string for a PowerShell single-quoted literal.
ps_quote() { local s=${1//\'/\'\'}; printf "'%s'" "$s"; }
