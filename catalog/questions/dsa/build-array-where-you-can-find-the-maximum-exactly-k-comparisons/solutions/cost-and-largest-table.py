MOD = 10**9 + 7


def num_of_arrays(n: int, m: int, k: int) -> int:
    # ways[c][v]: arrays built so far with c raises whose largest value is v.
    ways = [[0] * (m + 1) for _ in range(k + 1)]
    ways[0][0] = 1  # the empty array: the running best is 0
    for _ in range(n):
        nxt = [[0] * (m + 1) for _ in range(k + 1)]
        for c in range(k + 1):
            below = 0  # arrays with c - 1 raises and a largest value under v
            for v in range(1, m + 1):
                if c > 0:
                    below = (below + ways[c - 1][v - 1]) % MOD
                nxt[c][v] = (v * ways[c][v] + below) % MOD
        ways = nxt
    return sum(ways[k][1:]) % MOD
