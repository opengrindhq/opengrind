def unique_paths(m: int, n: int) -> int:
    # Every route makes total moves, k of them along the shorter side: count the ways to place those k.
    total = m + n - 2
    k = min(m, n) - 1
    ways = 1
    for i in range(1, k + 1):
        factor = total - k + i
        # ways is a route count again after each pass, so the division is exact.
        ways = ways * factor // i
    return ways
