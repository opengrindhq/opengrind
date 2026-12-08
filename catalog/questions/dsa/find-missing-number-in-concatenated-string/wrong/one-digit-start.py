def find_missing(s: str) -> int:
    # Wrong on purpose: the first piece is always a single digit.
    n = len(s)

    def go(pos, prev, skips, missing):
        if pos == n:
            return missing if skips == 1 else None
        for m in range(1, 7):
            if pos + m > n or (m > 1 and s[pos] == '0'):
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

    r = go(1, int(s[0]), 0, None)
    return -1 if r is None else r
