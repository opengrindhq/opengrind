def license_key_formatting(s: str, k: int) -> str:
    # Wrong on purpose: when the length divides evenly the first block is empty, but a dash is still added.
    key = s.replace("-", "").upper()
    head = key[: len(key) % k]
    rest = [key[i:i + k] for i in range(len(key) % k, len(key), k)]
    return "-".join([head] + rest)
