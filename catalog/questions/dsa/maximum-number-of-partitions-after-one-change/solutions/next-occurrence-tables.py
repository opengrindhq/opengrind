def max_partitions_after_operations(s: str, k: int) -> int:
    n = len(s)
    codes = [ord(ch) - 97 for ch in s]
    # nxt[i][c]: first index >= i holding letter c, or n when there is none
    nxt = [None] * (n + 1)
    nxt[n] = [n] * 26
    for i in range(n - 1, -1, -1):
        row = nxt[i + 1][:]
        row[codes[i]] = i
        nxt[i] = row
    # fresh[i]: pieces in s[i:] when a piece starts at i and nothing changes
    fresh = [0] * (n + 1)
    for i in range(n - 1, -1, -1):
        cut = sorted(nxt[i])[k] if k < 26 else n
        fresh[i] = 1 + fresh[cut] if cut < n else 1
    best = fresh[0]
    # The unchanged string's open piece before position p: its letters, its size, and the pieces before it.
    mask, size, cnt = 0, 0, 0
    for p in range(n):
        row = nxt[p + 1]
        vals = sorted(row[c] for c in range(26) if not mask >> c & 1)
        m = k - size
        a = p if m == 0 else (vals[m - 1] if m - 1 < len(vals) else n)
        f = vals[m] if m < len(vals) else n
        for x in range(26):
            if mask >> x & 1:
                e = f
            elif a < n and a < row[x]:
                e = a
            else:
                e = f
            if e == p:
                # The changed letter starts a new piece, which then holds x and up to k more letters.
                others = sorted(row[c] for c in range(26) if c != x)
                e2 = others[k - 1] if k - 1 < len(others) else n
                total = cnt + 2 + (fresh[e2] if e2 < n else 0)
            elif e < n:
                total = cnt + 1 + fresh[e]
            else:
                total = cnt + 1
            if total > best:
                best = total
        c = codes[p]
        if mask >> c & 1:
            pass
        elif size == k:
            cnt += 1
            mask, size = 1 << c, 1
        else:
            mask |= 1 << c
            size += 1
    return best
