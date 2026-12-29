def max_removal_score(s: str) -> int:
    n = len(s)
    full = 1 << n
    size = [0] * full
    pal = [False] * full
    for mask in range(1, full):
        chars = [s[i] for i in range(n) if (mask >> i) & 1]
        size[mask] = len(chars)
        pal[mask] = chars == chars[::-1]
    best = [0] * full
    for mask in range(1, full):
        low = mask & -mask  # the first letter still here: some piece has to take it
        rest = mask ^ low
        result = 0
        sub = rest
        while True:
            piece = sub | low
            left = mask ^ piece
            if pal[piece]:
                total = size[piece] ** 2 + best[left]
                result = max(result, total)
            if sub == 0:
                break
            sub = (sub - 1) & rest
        best[mask] = result
    return best[full - 1]
