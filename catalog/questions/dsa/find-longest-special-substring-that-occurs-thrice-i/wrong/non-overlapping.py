def maximum_length(s: str) -> int:
    # Wrong on purpose: counts only copies that share no letter, so aaa in aaaaa is counted once, not three times.
    n = len(s)
    counts = {}
    start = 0
    while start < n:
        end = start
        while end < n and s[end] == s[start]:
            end += 1
        stretch = end - start
        table = counts.setdefault(s[start], [0] * (n + 1))
        for k in range(1, stretch + 1):
            copies = stretch // k
            table[k] += copies
        start = end
    best = -1
    for table in counts.values():
        for k in range(n, 0, -1):
            if table[k] >= 3:
                best = max(best, k)
                break
    return best
