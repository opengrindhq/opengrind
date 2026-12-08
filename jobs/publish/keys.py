"""The pointer's signing keys: make them, keep them in the login Keychain, read them back.

A private key is a 32-byte Ed25519 seed, kept as base64 in one Keychain item per key. It is never written to a file, a command
line or a log: this module hands it over through the standard input of `security -i` when storing, and through a pipe when reading. Only public
keys are ever printed.

    python jobs/publish/keys.py make <id> [<id> ...]     makes keys, keeps each in the Keychain as opengrind-pointer-key-<id>,
                                                         and prints their public halves for formats/server.json
    python jobs/publish/keys.py public <id>              prints one public half
"""
import base64, os, subprocess, sys

from cryptography.hazmat.primitives import serialization
from cryptography.hazmat.primitives.asymmetric.ed25519 import Ed25519PrivateKey

ACCOUNT = "opengrind"


def service(key_id):
    return f"opengrind-pointer-key-{key_id}"


def public_of(seed_b64):
    key = Ed25519PrivateKey.from_private_bytes(base64.b64decode(seed_b64))
    raw = key.public_key().public_bytes(serialization.Encoding.Raw, serialization.PublicFormat.Raw)
    return base64.b64encode(raw).decode()


def keychain_put(name, secret):
    """Stores a secret as a generic password. `security -i` reads its commands from stdin, so the secret is on no command line."""
    run = subprocess.run(["security", "-i"], input=f"add-generic-password -a {ACCOUNT} -s {name} -w {secret}\n", capture_output=True, text=True, timeout=30)
    if run.returncode or "already exists" in run.stderr:
        raise RuntimeError(f"could not store {name} in the Keychain (it may exist already; nothing was changed)")


def keychain_get(name):
    run = subprocess.run(["security", "find-generic-password", "-a", ACCOUNT, "-s", name, "-w"], capture_output=True, text=True)
    if run.returncode:
        raise RuntimeError(f"{name} is not in the Keychain")
    return run.stdout.strip()


def main():
    command, *ids = sys.argv[1:]
    if command == "make" and ids:
        for key_id in ids:
            seed = base64.b64encode(os.urandom(32)).decode()
            keychain_put(service(key_id), seed)
            assert keychain_get(service(key_id)) == seed
            print(f"{key_id}: {public_of(seed)}")
    elif command == "public" and len(ids) == 1:
        print(public_of(keychain_get(service(ids[0]))))
    else:
        sys.exit(__doc__)


if __name__ == "__main__":
    main()
