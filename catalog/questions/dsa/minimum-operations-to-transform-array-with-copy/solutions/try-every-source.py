def min_operations(a, b):
    a = sorted(a)
    b = sorted(b)
    n = len(a)
    best = float("inf")
    for k in range(n):
        # Write a[k] twice, then line a up with b, place by place.
        lineup = a[:k + 1] + a[k:]
        before = sum(abs(lineup[t] - b[t]) for t in range(k))
        after = sum(abs(lineup[t] - b[t]) for t in range(k + 2, n + 1))
        # The copied entry and its copy share their walk, so they cost one stretch.
        source, small, large = a[k], b[k], b[k + 1]
        spread = max(source, large) - min(source, small)
        total = before + spread + after
        best = min(best, total)
    return best + 1
