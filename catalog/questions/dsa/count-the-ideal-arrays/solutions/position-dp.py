def ideal_arrays(n: int, max_value: int) -> int:
    MOD = 10**9 + 7
    # ways[v]: ideal arrays of the current length that end at v.
    ways = [1] * (max_value + 1)
    ways[0] = 0
    for _ in range(n - 1):
        nxt = [0] * (max_value + 1)
        for d in range(1, max_value + 1):
            if ways[d]:
                for m in range(d, max_value + 1, d):
                    nxt[m] += ways[d]
        ways = [x % MOD for x in nxt]
    return sum(ways) % MOD
