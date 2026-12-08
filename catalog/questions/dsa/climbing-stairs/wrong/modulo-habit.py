def climb_stairs(n):
    # Wrong on purpose: keeps every count modulo 10^9 + 7, a habit from problems that ask for that.
    mod = 10 ** 9 + 7
    before, ways = 1, 1
    for _ in range(n - 1):
        before, ways = ways, (before + ways) % mod
    return ways
