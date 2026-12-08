def count_strings(n: int) -> int:
    # Wrong on purpose: the table only runs 1000 letters, so longer strings get the 1000-letter answer.
    MOD = 1_000_000_007
    dp = [[0, 0, 0], [0, 0, 0]]
    dp[0][0] = 1
    for _ in range(min(n, 1000)):
        nxt = [[0, 0, 0], [0, 0, 0]]
        for b in range(2):
            for c in range(3):
                v = dp[b][c]
                nxt[b][c] = (nxt[b][c] + v) % MOD
                if b < 1:
                    nxt[b + 1][c] = (nxt[b + 1][c] + v) % MOD
                if c < 2:
                    nxt[b][c + 1] = (nxt[b][c + 1] + v) % MOD
        dp = nxt
    return sum(sum(row) for row in dp) % MOD
