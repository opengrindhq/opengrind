def find_missing(s: str) -> int:
    # Wrong on purpose: a piece such as 03 is read as the number 3, so leading zeros are allowed.
    n = len(s)

    def go(pos, prev, skips, missing):
        if pos == n:
            return missing if skips == 1 else None
        for m in range(1, 7):
            if pos + m > n:
                break
            w = int(s[pos:pos + m])
            if w == prev + 1:
                r = go(pos + m, w, skips, missing)
            elif w == prev + 2 and skips == 0:
                r = go(pos + m, w, 1, prev + 1)
            else:
                continue
            if r is not None:
                return r
        return None

    for m in range(1, 7):
        if m > n:
            break
        r = go(m, int(s[:m]), 0, None)
        if r is not None:
            return r
    return -1
