MOD = 10**9 + 7


def num_of_arrays(n: int, m: int, k: int) -> int:
    # Wrong on purpose: an element equal to the running best also counts as a new best.
    ways = [[0] * (m + 1) for _ in range(k + 1)]
    ways[0][0] = 1
    for _ in range(n):
        nxt = [[0] * (m + 1) for _ in range(k + 1)]
        for c in range(k + 1):
            total = ways[c - 1][0] if c > 0 else 0
            for v in range(1, m + 1):
                if c > 0:
                    total = (total + ways[c - 1][v]) % MOD
                nxt[c][v] = ((v - 1) * ways[c][v] + total) % MOD
        ways = nxt
    return sum(ways[k][1:]) % MOD
