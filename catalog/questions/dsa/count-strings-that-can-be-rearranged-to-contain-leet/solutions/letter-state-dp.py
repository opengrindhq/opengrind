MOD = 10**9 + 7


def string_count(n: int) -> int:
    # State: how many l (at most 1), e (at most 2) and t (at most 1) the string has so far.
    def index(l: int, e: int, t: int) -> int:
        return (l * 3 + e) * 2 + t

    dp = [0] * 12
    dp[index(0, 0, 0)] = 1
    for _ in range(n):
        nxt = [0] * 12
        for l in range(2):
            for e in range(3):
                for t in range(2):
                    v = dp[index(l, e, t)]
                    if not v:
                        continue
                    nxt[index(1, e, t)] += v
                    nxt[index(l, min(2, e + 1), t)] += v
                    nxt[index(l, e, 1)] += v
                    nxt[index(l, e, t)] += 23 * v
        dp = [x % MOD for x in nxt]
    return dp[index(1, 2, 1)]
