def unique_paths(m: int, n: int) -> int:
    # Every route has the same number of downs and rights, so count the ways to order those moves.
    total = m + n - 2
    k = min(m, n) - 1
    ways = 1
    for i in range(1, k + 1):
        # Each step is a whole number, so the division is exact.
        ways = ways * (total - k + i) // i
    return ways
