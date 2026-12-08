def maximum_length(s: str) -> int:
    # Wrong on purpose: counts only non-overlapping copies, so aaa in aaaaa is counted once, not three times.
    n = len(s)
    counts = {}
    start = 0
    while start < n:
        end = start
        while end < n and s[end] == s[start]:
            end += 1
        block = end - start
        table = counts.setdefault(s[start], [0] * (n + 1))
        for k in range(1, block + 1):
            table[k] += block // k
        start = end
    best = -1
    for table in counts.values():
        for k in range(n, 0, -1):
            if table[k] >= 3:
                best = max(best, k)
                break
    return best
