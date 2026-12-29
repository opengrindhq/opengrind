def max_partitions_after_operations(s: str, k: int) -> int:
    n = len(s)
    codes = [ord(ch) - 97 for ch in s]
    # nxt[i][c]: first index >= i holding letter c, or n when there is none
    nxt = [None] * n + [[n] * 26]
    for i in range(n - 1, -1, -1):
        row = nxt[i + 1][:]
        row[codes[i]] = i
        nxt[i] = row
    # fresh[start]: pieces in s[start:] when a piece starts there and nothing changes
    fresh = [0] * (n + 1)
    for start in range(n - 1, -1, -1):
        cut = sorted(nxt[start])[k] if k < 26 else n
        fresh[start] = 1 + fresh[cut]
    best = fresh[0]
    # The open piece just before position p: its letters, how many there are, and the pieces done before it.
    mask, size, done = 0, 0, 0
    for p in range(n):
        ahead = nxt[p + 1]
        absent = sorted(ahead[c] for c in range(26) if not mask >> c & 1) + [n]
        late = absent[k - size]  # the cut when the changed letter takes no extra place
        if size < k:
            # A new letter takes one place, so the cut comes one new letter sooner.
            early, later, before = absent[k - size - 1], late, done
        else:
            # No place is left: a letter the open piece lacks starts the next piece at p.
            nearest = sorted(ahead) + [n]
            early, later, before = nearest[k - 1], nearest[k], done + 1
        joins = done + 1 + fresh[late]
        splits = before + 1 + fresh[early]
        slower = before + 1 + fresh[later]
        # x is held already, or is new up to the cut, or comes again before it.
        totals = [joins if mask >> x & 1 else splits if early < ahead[x] else slower for x in range(26)]
        best = max(best, max(totals))
        c = codes[p]
        if mask >> c & 1:
            continue
        if size == k:
            done, mask, size = done + 1, 0, 0
        mask, size = mask | 1 << c, size + 1
    return best
