"""The optional evidence file, formats/publisher.json evidenceFile: a SQLite database in the format of formats/evidence.sql,
compressed with xz and encrypted at rest with AES-256-GCM.

12-byte nonce, then ciphertext, then the 16-byte tag. The file's name is the additional data, so a renamed file doesn't open.
The key is 32 bytes, base64, in OPENGRIND_EVIDENCE_KEY.
"""
import base64, lzma, os, re
from pathlib import Path

from cryptography.hazmat.primitives.ciphers.aead import AESGCM

NAME = re.compile(r"^evidence-[0-9]{4}-[0-9]{2}-[0-9]{2}\.db\.xz\.enc$")   # the date it was made; the newest is used


def pack(db_path, folder, name, key_b64, nonce=None):
    data = lzma.compress(Path(db_path).read_bytes(), format=lzma.FORMAT_XZ, check=lzma.CHECK_CRC64, preset=6)
    nonce = nonce or os.urandom(12)
    path = Path(folder) / name
    path.write_bytes(nonce + AESGCM(base64.b64decode(key_b64)).encrypt(nonce, data, name.encode()))
    return path


def newest(folder):
    names = sorted(p.name for p in Path(folder).iterdir() if NAME.match(p.name)) if folder and Path(folder).is_dir() else []
    return Path(folder) / names[-1] if names else None


def unpack(path, key_b64, out):
    """Decrypts and decompresses into `out`. A wrong key, a renamed file or a changed byte raises."""
    path = Path(path)
    raw = path.read_bytes()
    plain = AESGCM(base64.b64decode(key_b64)).decrypt(raw[:12], raw[12:], path.name.encode())
    Path(out).write_bytes(lzma.decompress(plain))
    return out
