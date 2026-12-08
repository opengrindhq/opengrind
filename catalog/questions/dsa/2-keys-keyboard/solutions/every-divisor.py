def min_steps(n: int) -> int:
    # best[i]: fewest steps to show exactly i letters. Reaching i from a screen of d letters costs
    # one copy plus (i / d - 1) pastes, so it costs best[d] + i // d.
    best = [0] * (n + 1)
    for i in range(2, n + 1):
        best[i] = i
        for d in range(2, i):
            if i % d == 0:
                best[i] = min(best[i], best[d] + i // d)
    return best[n]
