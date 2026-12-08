def min_steps(n: int) -> int:
    best = [0] * (n + 1)
    for v in range(2, n + 1):
        here = best[v - 1] + 1
        if v % 2 == 0:
            here = min(here, best[v // 2] + 1)
        if v % 3 == 0:
            here = min(here, best[v // 3] + 1)
        best[v] = here
    return best[n]
