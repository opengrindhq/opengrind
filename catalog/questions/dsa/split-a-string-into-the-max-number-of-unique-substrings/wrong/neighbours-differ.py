def max_unique_split(s: str) -> int:
    # Wrong on purpose: only two pieces side by side must differ; a piece may repeat one further away.
    n = len(s)
    best = 0

    def go(start, prev, count):
        nonlocal best
        if start == n:
            best = max(best, count)
            return
        for end in range(start + 1, n + 1):
            piece = s[start:end]
            if piece != prev:
                go(end, piece, count + 1)

    go(0, None, 0)
    return best
