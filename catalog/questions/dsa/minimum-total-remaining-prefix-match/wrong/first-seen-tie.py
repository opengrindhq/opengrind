def best_prefix(strings: list[str]) -> str:
    # Wrong on purpose: returns the first most common prefix seen, not the smallest one among ties.
    n = len(strings)
    counts: dict[str, int] = {}
    for s in strings:
        if len(s) >= n:
            prefix = s[:n]
            counts[prefix] = counts.get(prefix, 0) + 1
    if not counts:
        return 'a' * n
    best = max(counts.values())
    for p, c in counts.items():
        if c == best:
            return p
