def license_key_formatting(s: str, k: int) -> str:
    key = s.replace("-", "").upper()
    pos = len(key) - k
    while pos > 0:
        key = key[:pos] + "-" + key[pos:]
        pos -= k
    return key
