#!/bin/bash
# Builds the Windows release packages on the Windows build VM and pulls them to the Mac. Nothing is signed with a real
# certificate, uploaded or submitted. Read windows/tools/package.ps1 for what comes out and how to sign for real.
#
#   windows/tools/package.sh                 push windows/, shared/ and formats/, build x64 and Arm64 (test-signed), pull to ~/.cache/opengrind-package/<version>/
#   windows/tools/package.sh --test          after the build, install the Arm64 package in the VM, start it, check it ran, made its catalog with no error
#                                            in its log and draws the orb with Direct3D, uninstall it
#   windows/tools/package.sh --tour         the same, and the shared tour (shared/tour.json) runs from the installed app, its online assessment stops
#                                            reading the built catalog (mac/build/catalog) as jobs/local/local.sh windows does; its pictures come to
#                                            ~/.cache/opengrind-tour/windows-msix/, beside the unpackaged app's
#   windows/tools/package.sh --runner        install the package and run windows/tools/runner-tour.json: Two Sum in every language, so each runtime is downloaded
#                                            into the package's folder and runs in the sandbox (the first run on a PC with nothing installed); pictures and
#                                            tour.txt come to ~/.cache/opengrind-tour/windows-msix-runner/
#   windows/tools/package.sh --arm64         one architecture only (--x64 likewise)
#   windows/tools/package.sh --no-push       build what is already in the VM
#
# Other options go to package.ps1 as they are: -Pfx, -PfxPassword, -IdentityName, -Publisher, -PublisherDisplayName, -BaseUrl.
# The Google Desktop client's secret comes from OPENGRIND_GOOGLE_DESKTOP_CLIENT_SECRET, or that line of the file OPENGRIND_ENV_FILE names; it reaches
# the VM through ssh's input, never a command line, and package.ps1 deletes it after the build. Without it the package has no Google sign-in.
# The VM must be running (windows/tools/vm/win.sh start); lanes working at once each set OG_LANE, as with jobs/local/local.sh windows.
set -euo pipefail
cd "$(dirname "$0")/../.."
win=windows/tools/vm/win.sh
root='C:\og'"${OG_LANE:+-$OG_LANE}"
push=1 test=0 tour=0 runner=0 platforms="" pass=()
while [ $# -gt 0 ]; do
  case "$1" in
    --test) test=1 ;;
    --tour) test=1 tour=1 ;;
    --runner) test=1 tour=1 runner=1 ;;
    --no-push) push=0 ;;
    --arm64) platforms="ARM64" ;;
    --x64) platforms="x64" ;;
    -h|--help) sed -n 2,15p "$0"; exit 0 ;;
    *) pass+=("$1") ;;
  esac
  shift
done
[ "$push" = 0 ] || "$win" push windows shared formats mac/Sources/OpenGrindCore/Resources
# The online assessment stops' questions from the built catalog (mac/scripts/bundle-catalog.sh), so their hidden tests need no network,
# as jobs/local/local.sh windows does for the unpackaged app.
tourcatalog=""
if [ "$tour" = 1 ] && [ "$runner" = 0 ] && [ -d mac/build/catalog/q ]; then
  if [ "$push" = 1 ]; then
    rm -rf mac/build/tour-catalog && mkdir -p mac/build/tour-catalog/q
    for id in $(python3 -c 'import json; print(" ".join(sorted({i for s in json.load(open("shared/tour.json"))["stops"] if s["open"].startswith("assessment-") for i in s["open"].split(":", 1)[1].split("+")})))'); do
      cp "mac/build/catalog/q/$id.json" mac/build/tour-catalog/q/
    done
    "$win" push mac/build/tour-catalog
  fi
  tourcatalog="$root\\mac\\build\\tour-catalog"
elif [ "$tour" = 1 ] && [ "$runner" = 0 ]; then
  echo "package.sh: no mac/build/catalog (mac/scripts/bundle-catalog.sh): the online assessment stops have only their examples" >&2
fi
args=()
[ -z "$platforms" ] || args+=(-Platforms "$platforms")
secret="${OPENGRIND_GOOGLE_DESKTOP_CLIENT_SECRET:-}"
if [ -z "$secret" ] && [ -n "${OPENGRIND_ENV_FILE:-}" ] && [ -f "$OPENGRIND_ENV_FILE" ]; then
  secret="$(sed -n 's/^OPENGRIND_GOOGLE_DESKTOP_CLIENT_SECRET=//p' "$OPENGRIND_ENV_FILE" | head -1 | tr -d '\r"'"'"'')"
fi
if [ -n "$secret" ]; then
  secretfile="$root\\.vm\\google-secret"
  printf '%s' "$secret" | "$win" ssh "powershell -NoProfile -Command \"[IO.File]::WriteAllText('$secretfile', [Console]::In.ReadToEnd())\""
  args+=(-GoogleSecretFile "$secretfile")
else
  echo "package.sh: no OPENGRIND_GOOGLE_DESKTOP_CLIENT_SECRET (or OPENGRIND_ENV_FILE): this package has no Google sign-in" >&2
fi
unset secret
"$win" ssh "powershell -NoProfile -ExecutionPolicy Bypass -File $root\\windows\\tools\\package.ps1 ${args[*]:-} ${pass[*]:-}"
version="$(sed -n 's:.*<Version>\(.*\)</Version>.*:\1:p' windows/OpenGrind.App/OpenGrind.App.csproj | head -1)"
if [ "$test" = 1 ]; then
  dir="$root\\windows\\build\\package\\$version"
  pkg="OpenGrind_${version}_arm64.msix"
  code=0 more="-OrbCheck" wait=240
  if [ "$tour" = 1 ]; then
    "$win" ssh "if exist $root\\.vm\\tour rmdir /s /q $root\\.vm\\tour" || true
    tourfile="$root\\shared\\tour.json" quiet=2100
    [ "$runner" = 0 ] || { tourfile="$root\\windows\\tools\\runner-tour.json"; quiet=1800; }
    more="-Tour $tourfile -Snapshots $root\\.vm\\tour -WaitForExit $quiet" wait=$((quiet + 100))
    [ -z "$tourcatalog" ] || more="$more -TourCatalog $tourcatalog"
  fi
  RUN_UI_TIMEOUT=$wait "$win" run-ui 'C:\Windows\System32\WindowsPowerShell\v1.0\powershell.exe' \
    "-NoProfile -ExecutionPolicy Bypass -File $root\\windows\\tools\\package-test.ps1 -Package $dir\\$pkg -Certificate $dir\\OpenGrind-test.cer $more" || code=$?
  "$win" ssh 'type %TEMP%\og-package-test.log' | sed -n '/^== install/,/^Windows PowerShell transcript end/p' | grep -v '^\*\*\*'
  [ "$code" = 0 ] || { echo "package.sh: the install test failed (exit $code)" >&2; exit "$code"; }
fi
if [ "$tour" = 1 ]; then
  pictures="$HOME/.cache/opengrind-tour/windows-msix${OG_LANE:+-$OG_LANE}"
  [ "$runner" = 0 ] || pictures="$HOME/.cache/opengrind-tour/windows-msix-runner${OG_LANE:+-$OG_LANE}"
  mkdir -p "$pictures"
  for name in $("$win" ssh "dir /b $root\\.vm\\tour" | tr -d '\r'); do "$win" pull "$root\\.vm\\tour\\$name" "$pictures/$name"; done
  echo "package.sh: tour pictures in $pictures"
fi
# Not under windows/: the next push would copy 130 MB of packages back into the VM.
out="$HOME/.cache/opengrind-package${OG_LANE:+-$OG_LANE}/$version"
mkdir -p "$out"
listing="$("$win" ssh "dir /b $root\\windows\\build\\package\\$version")"
for f in $listing; do
  f="$(printf '%s' "$f" | tr -d '\r')"
  "$win" pull "$root\\windows\\build\\package\\$version\\$f" "$out/$f"
done
echo "package.sh: $out"
ls -l "$out"
