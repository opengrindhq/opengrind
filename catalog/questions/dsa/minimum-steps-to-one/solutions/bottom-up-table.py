def min_steps(n: int) -> int:
    best = [0] * (n + 1)  # best[v]: fewest moves from v to 1
    for v in range(2, n + 1):
        here = best[v - 1] + 1
        if v % 2 == 0:
            half = v // 2
            here = min(here, best[half] + 1)
        if v % 3 == 0:
            third = v // 3
            here = min(here, best[third] + 1)
        best[v] = here
    return best[n]
