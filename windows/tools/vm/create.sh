#!/bin/bash
# Make the OpenGrind Windows 11 Arm64 build VM from the ISO, unattended, and leave it shut down
# with SSH, auto-logon and the .NET 10 SDK working. Takes about an hour; safe to run again
# with --force (wipes the disk and starts over).
#
# Needs in $VM_DIR: Win11_arm64_en-us.iso. Fetches virtio-win.iso (Fedora project) if missing.
set -euo pipefail
HERE="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
# shellcheck source=lib.sh
source "$HERE/lib.sh"

FORCE=0
[[ "${1:-}" == "--force" ]] && FORCE=1

ISO="${ISO:-$VM_DIR/Win11_arm64_en-us.iso}"
VIRTIO_ISO="$VM_DIR/virtio-win.iso"
VIRTIO_URL="https://fedorapeople.org/groups/virt/virtio-win/direct-downloads/stable-virtio/virtio-win.iso"
STAGE="$VM_DIR/unattend"
SECONDS=0

[[ -x "$QEMU" ]] || die "QEMU not found at $QEMU"
[[ -f "$ISO" ]] || die "Windows ISO not found at $ISO"
if vm_running; then die "the VM is running; stop it first (win.sh stop)"; fi
if [[ -f "$VM_DIR/disk.qcow2" && $FORCE == 0 ]]; then die "$VM_DIR/disk.qcow2 exists; use --force to rebuild"; fi
mkdir -p "$VM_DIR"

if [[ ! -s "$VIRTIO_ISO" ]]; then
  log "downloading virtio-win drivers"
  curl -fL --retry 3 -o "$VIRTIO_ISO.part" "$VIRTIO_URL"
  mv "$VIRTIO_ISO.part" "$VIRTIO_ISO"
fi

log "password and SSH key"
if [[ ! -f "$VM_DIR/credentials" ]]; then
  umask 077
  pw="Og$(openssl rand -hex 12)"
  printf 'user=dev\npassword=%s\n' "$pw" > "$VM_DIR/credentials"
  umask 022
fi
chmod 600 "$VM_DIR/credentials"
pw=$(sed -n 's/^password=//p' "$VM_DIR/credentials")
[[ -f "$KEY" ]] || ssh-keygen -q -t ed25519 -N "" -C "opengrind-win11" -f "$KEY"
rm -f "$VM_DIR/known_hosts"

log "unattend media"
rm -rf "$STAGE" && mkdir -p "$STAGE/drivers"
( umask 077
  sed "s/@PASSWORD@/$pw/g" "$HERE/autounattend.xml.template" > "$STAGE/autounattend.xml"
  sed "s/@PASSWORD@/$pw/g" "$HERE/og-setup.ps1.template" > "$STAGE/og-setup.ps1" )
cp "$KEY.pub" "$STAGE/authorized_keys"
mnt=$(mktemp -d)
hdiutil attach -readonly -nobrowse -mountpoint "$mnt" "$VIRTIO_ISO" >/dev/null 2>&1
cp -R "$mnt/NetKVM/w11/ARM64" "$STAGE/drivers/netkvm"
# Display driver: without it Windows can't draw on virtio-gpu ("Display output is not active");
# with it the desktop takes the xres/yres size lib.sh gives QEMU. ramfb has no size setting (800x600).
cp -R "$mnt/viogpudo/w11/ARM64" "$STAGE/drivers/viogpudo"
hdiutil detach "$mnt" >/dev/null 2>&1
rm -f "$VM_DIR/unattend.iso"
hdiutil makehybrid -quiet -iso -joliet -default-volume-name OGSETUP -o "$VM_DIR/unattend.iso" "$STAGE"
rm -f "$STAGE/autounattend.xml" "$STAGE/og-setup.ps1"   # the ISO keeps them; no loose copies

log "disk and firmware"
rm -f "$VM_DIR/disk.qcow2" "$VM_DIR/efivars.fd"
"$QEMU_IMG" create -q -f qcow2 "$VM_DIR/disk.qcow2" 64G
cp "$QEMU_SHARE/edk2-arm-vars.fd" "$VM_DIR/efivars.fd"

log "booting the installer"
# shellcheck disable=SC2046
$(qemu_cmd \
  -drive "if=none,id=inst,media=cdrom,readonly=on,file=$ISO" -device usb-storage,bus=xhci.0,drive=inst,bootindex=2 \
  -drive "if=none,id=ans,media=cdrom,readonly=on,file=$VM_DIR/unattend.iso" -device usb-storage,bus=xhci.0,drive=ans)

# "Press any key to boot from CD or DVD": keep pressing for the first minute only.
# Later boots come from the disk, and a key press then would start setup again.
# Not Enter: Setup is up within the minute and Enter there clicks Cancel.
for _ in $(seq 1 40); do monitor "sendkey x"; sleep 1.5; done

log "Windows setup is running (30-60 minutes); waiting for SSH"
wait_ssh $((120 * 60)) || die "SSH did not come up; look at the screen with: win.sh screen /tmp/s.png"
until vm_ssh "if exist C:\\og-setup-done.txt echo done" 2>/dev/null | grep -q done; do sleep 10; done
log "SSH works after $((SECONDS / 60)) min"

log "provisioning (.NET 10 SDK, Defender exclusions)"
ps_run "$HERE/provision.ps1"

log "restarting to check auto-logon and the installed tools"
"$HERE/win.sh" stop
"$HERE/win.sh" start
vm_ssh "dotnet --version"
"$HERE/win.sh" status
"$HERE/win.sh" stop
log "done in $((SECONDS / 60)) min; start it with: win.sh start"
