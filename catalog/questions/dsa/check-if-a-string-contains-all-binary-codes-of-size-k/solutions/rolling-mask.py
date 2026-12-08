def has_all_codes(s: str, k: int) -> bool:
    total = 1 << k
    if len(s) - k + 1 < total:
        return False
    mask = total - 1
    seen = [False] * total
    found = 0
    code = 0
    for i, ch in enumerate(s):
        code = ((code << 1) | (1 if ch == "1" else 0)) & mask
        if i >= k - 1 and not seen[code]:
            seen[code] = True
            found += 1
            if found == total:
                return True
    return False
