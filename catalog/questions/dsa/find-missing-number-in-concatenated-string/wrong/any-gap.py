def find_missing(s: str) -> int:
    # Wrong on purpose: any jump of two or more counts as one left-out value, and the first split found wins.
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
            elif w > prev + 1 and skips == 0:
                r = go(pos + m, w, 1, prev + 1)
            else:
                continue
            if r is not None:
                return r
        return None

    for m in range(1, 7):
        if m > n or (m > 1 and s[0] == '0'):
            break
        r = go(m, int(s[:m]), 0, None)
        if r is not None:
            return r
    return -1
