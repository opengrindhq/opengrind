def min_steps(n: int) -> int:
    # Wrong on purpose: the divide-by-3 move is never used.
    best = [0] * (n + 1)
    for v in range(2, n + 1):
        here = best[v - 1] + 1
        if v % 2 == 0:
            half = v // 2
            here = min(here, best[half] + 1)
        best[v] = here
    return best[n]
