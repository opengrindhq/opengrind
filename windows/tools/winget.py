#!/usr/bin/env python3
"""Fills the winget manifest (windows/tools/winget/*.template) from the packages package.ps1 built. Nothing is submitted: the
three files it writes are what a pull request to the winget package repository carries, once the maintainer has uploaded the packages.

  windows/tools/winget.py <package folder> <download url> [-o <out folder>]
      <package folder>   the one package.sh pulled: it holds OpenGrind_<v>_x64.msix and OpenGrind_<v>_arm64.msix
      <download url>     where those two files will be, with no trailing slash (the release's download address)

It reads, from the packages themselves: the version and the publisher from AppxManifest.xml, the SHA-256 of each file, the SHA-256 of each file's
signature (`winget hash --msix` computes the same: the hash of AppxSignature.p7x), and the package family name (made from the name and the publisher the
way Windows makes it, so it matches `Get-AppxPackage` on an installed copy). It refuses a package whose publisher still reads CN=OpenGrind: that is the
placeholder, and a package signed for a test is not one to submit.
"""
import argparse
import hashlib
import pathlib
import re
import sys
import zipfile
import xml.etree.ElementTree as ET

HERE = pathlib.Path(__file__).resolve().parent
ALPHABET = "0123456789abcdefghjkmnpqrstvwxyz"


def family_name(name: str, publisher: str) -> str:
    """Windows' package family name: the name, an underscore, and 13 characters from a hash of the publisher."""
    digest = hashlib.sha256(publisher.encode("utf-16-le")).digest()[:8]
    bits = "".join(f"{b:08b}" for b in digest) + "0"
    return name + "_" + "".join(ALPHABET[int(bits[i:i + 5], 2)] for i in range(0, 65, 5))


def read(package: pathlib.Path) -> dict:
    with zipfile.ZipFile(package) as z:
        identity = ET.fromstring(z.read("AppxManifest.xml")).find("{http://schemas.microsoft.com/appx/manifest/foundation/windows10}Identity")
        signature = hashlib.sha256(z.read("AppxSignature.p7x")).hexdigest().upper()
    return {
        "name": identity.get("Name"), "publisher": identity.get("Publisher"), "version": identity.get("Version"),
        "sha": hashlib.sha256(package.read_bytes()).hexdigest().upper(), "signature": signature,
    }


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("folder", type=pathlib.Path)
    parser.add_argument("url")
    parser.add_argument("-o", "--out", type=pathlib.Path, default=None)
    parser.add_argument("--allow-placeholder", action="store_true", help="fill the files from a test build, to see them (never to submit)")
    args = parser.parse_args()
    if args.url.endswith("/"):
        sys.exit("winget.py: the download url has no trailing slash")
    found = {arch: sorted(args.folder.glob(f"OpenGrind_*_{arch}.msix")) for arch in ("x64", "arm64")}
    for arch, files in found.items():
        if len(files) != 1:
            sys.exit(f"winget.py: expected one OpenGrind_<version>_{arch}.msix in {args.folder}, found {len(files)}")
    info = {arch: read(files[0]) for arch, files in found.items()}
    if len({(i["name"], i["publisher"], i["version"]) for i in info.values()}) != 1:
        sys.exit("winget.py: the two packages have different identities")
    identity = info["x64"]
    if identity["publisher"] == "CN=OpenGrind" and not args.allow_placeholder:
        sys.exit("winget.py: the packages carry the placeholder publisher CN=OpenGrind; build them with the Store's identity first (package.ps1 -IdentityName -Publisher)")
    version = identity["version"].rsplit(".", 1)[0] if identity["version"].endswith(".0") else identity["version"]
    values = {
        "VERSION": version,
        "FAMILY": family_name(identity["name"], identity["publisher"]),
        "PUBLISHER": identity["publisher"],
        "URL_X64": f"{args.url}/{found['x64'][0].name}", "SHA_X64": info["x64"]["sha"], "SIGNATURE_X64": info["x64"]["signature"],
        "URL_ARM64": f"{args.url}/{found['arm64'][0].name}", "SHA_ARM64": info["arm64"]["sha"], "SIGNATURE_ARM64": info["arm64"]["signature"],
    }
    out = args.out or args.folder / "winget" / version
    out.mkdir(parents=True, exist_ok=True)
    for template in sorted((HERE / "winget").glob("*.template")):
        text = template.read_text()
        for key, value in values.items():
            text = text.replace(f"@{key}@", value)
        left = re.findall(r"@[A-Z_0-9]+@", text)
        if left:
            sys.exit(f"winget.py: {template.name} has values nothing filled: {left}")
        (out / template.name.removesuffix(".template")).write_text(text)
    print(f"winget.py: {out}")
    for f in sorted(out.iterdir()):
        print(" ", f.name)


if __name__ == "__main__":
    main()
