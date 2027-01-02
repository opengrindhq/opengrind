def maximum_length(s: str) -> int:
    n = len(s)
    best = -1
    # Three copies need three starts, so the length is at most n - 2.
    for size in range(1, n - 1):
        counts = {}
        start = 0  # where the current block of one letter begins
        for end in range(n):
            if s[end] != s[start]:
                start = end
            # A copy ends here when the block has reached at least this size.
            if end - start + 1 >= size:
                counts[s[end]] = counts.get(s[end], 0) + 1
        most = max(counts.values(), default=0)
        if most >= 3:
            best = size
    return best
