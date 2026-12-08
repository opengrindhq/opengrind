"""The signed pointer, formats/latest.schema.json.

payload is JSON kept as a string, so what is signed is exactly what is served. sig is Ed25519 over the UTF-8 bytes of
'opengrind-latest-v1\\n' + the payload string. The key is a base64 32-byte seed, from the environment or the Keychain (keys.py).
"""
import base64, json, os

from cryptography.exceptions import InvalidSignature
from cryptography.hazmat.primitives import serialization
from cryptography.hazmat.primitives.asymmetric.ed25519 import Ed25519PrivateKey, Ed25519PublicKey

PREFIX = "opengrind-latest-v1\n"


def payload_text(payload):
    """The same payload always gives the same string: sorted names, no spaces."""
    return json.dumps(payload, sort_keys=True, separators=(",", ":"), ensure_ascii=False)


def sign(payload, key_id, seed_b64):
    text = payload_text(payload)
    signature = Ed25519PrivateKey.from_private_bytes(base64.b64decode(seed_b64)).sign((PREFIX + text).encode())
    return {"payload": text, "key": key_id, "sig": base64.b64encode(signature).decode()}


def public_of(seed_b64):
    raw = Ed25519PrivateKey.from_private_bytes(base64.b64decode(seed_b64)).public_key().public_bytes(serialization.Encoding.Raw, serialization.PublicFormat.Raw)
    return base64.b64encode(raw).decode()


def verify(pointer, keys):
    """True if the pointer's key is one of `keys` (id -> public key, base64) and the signature holds."""
    try:
        public = Ed25519PublicKey.from_public_bytes(base64.b64decode(keys[pointer["key"]]))
        public.verify(base64.b64decode(pointer["sig"]), (PREFIX + pointer["payload"]).encode())
        return True
    except (KeyError, ValueError, InvalidSignature):
        return False


def pointer_bytes(pointer):
    return json.dumps(pointer, sort_keys=True, separators=(",", ":")).encode()


def signing_key(env=os.environ):
    """(key id, seed). OPENGRIND_SIGNING_KEY holds the seed itself; OPENGRIND_SIGNING_KEYCHAIN names the Keychain item to read it from."""
    key_id = env.get("OPENGRIND_KEY_ID", "pub-1")
    if env.get("OPENGRIND_SIGNING_KEY"):
        return key_id, env["OPENGRIND_SIGNING_KEY"]
    if env.get("OPENGRIND_SIGNING_KEYCHAIN"):
        import keys
        return key_id, keys.keychain_get(env["OPENGRIND_SIGNING_KEYCHAIN"])
    raise SystemExit("no signing key: set OPENGRIND_SIGNING_KEY, or OPENGRIND_SIGNING_KEYCHAIN to the Keychain item's name")
