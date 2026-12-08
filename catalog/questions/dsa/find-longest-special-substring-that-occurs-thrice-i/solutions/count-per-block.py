def maximum_length(s: str) -> int:
    n = len(s)
    # counts[letter][k]: places where a piece of k copies of that letter starts, summed over every stretch of it.
    counts = {}
    start = 0
    while start < n:
        end = start
        while end < n and s[end] == s[start]:
            end += 1
        block = end - start
        table = counts.setdefault(s[start], [0] * (n + 1))
        # A stretch of length `block` holds block - k + 1 pieces of length k, overlaps included.
        for k in range(1, block + 1):
            table[k] += block - k + 1
        start = end
    best = -1
    for table in counts.values():
        for k in range(n, 0, -1):
            if table[k] >= 3:
                best = max(best, k)
                break
    return best
