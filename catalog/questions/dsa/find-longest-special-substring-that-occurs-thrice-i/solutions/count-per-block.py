def maximum_length(s: str) -> int:
    n = len(s)
    # counts[letter][k]: copies of the piece of length k made of that letter, added up over every stretch of it.
    counts = {}
    start = 0
    while start < n:
        end = start
        while end < n and s[end] == s[start]:
            end += 1
        stretch = end - start
        table = counts.setdefault(s[start], [0] * (n + 1))
        # A stretch holds stretch - k + 1 copies of the piece of length k, overlaps included.
        for k in range(1, stretch + 1):
            copies = stretch - k + 1
            table[k] += copies
        start = end
    best = -1
    for table in counts.values():
        for k in range(n, 0, -1):
            if table[k] >= 3:
                best = max(best, k)
                break
    return best
