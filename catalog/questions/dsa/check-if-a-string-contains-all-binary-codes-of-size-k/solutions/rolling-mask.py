def has_all_codes(s: str, k: int) -> bool:
    total = 1 << k
    if len(s) - k + 1 < total:
        return False
    mask = total - 1
    seen = [False] * total
    found = 0
    code = 0
    for i, ch in enumerate(s):
        shifted = (code << 1) | (1 if ch == "1" else 0)
        code = shifted & mask  # the mask drops the oldest bit
        if i >= k - 1:
            start = i - k + 1  # where this window starts
            if not seen[code]:
                seen[code] = True
                found += 1
                if found == total:
                    return True
    return False
