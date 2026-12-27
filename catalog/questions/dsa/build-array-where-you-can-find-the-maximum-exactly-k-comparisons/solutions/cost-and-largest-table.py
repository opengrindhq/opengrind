MOD = 10**9 + 7


def num_of_arrays(n: int, m: int, k: int) -> int:
    # ways[c][v]: arrays built so far with c raises whose largest value is v.
    ways = [[0] * (m + 1) for _ in range(k + 1)]
    ways[0][0] = 1  # the empty array: the running best is 0
    for length in range(1, n + 1):
        before = ways
        ways = [[0] * (m + 1) for _ in range(k + 1)]
        for c in range(k + 1):
            keep = [0] * (m + 1)  # the new value is at most v, and v was already the best
            rise = [0] * (m + 1)  # the new value is v, and it beats a smaller best
            for v in range(1, m + 1):
                keep[v] = v * before[c][v] % MOD
                if c > 0:
                    rise[v] = (rise[v - 1] + before[c - 1][v - 1]) % MOD
                ways[c][v] = (keep[v] + rise[v]) % MOD
    return sum(ways[k][1:]) % MOD
