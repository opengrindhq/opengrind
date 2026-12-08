def count_strings(n: int) -> int:
    # Wrong on purpose: the modulo is never applied, so large answers are not reduced.
    dp = [[0, 0, 0], [0, 0, 0]]
    dp[0][0] = 1
    for _ in range(n):
        nxt = [[0, 0, 0], [0, 0, 0]]
        for b in range(2):
            for c in range(3):
                v = dp[b][c]
                nxt[b][c] += v
                if b < 1:
                    nxt[b + 1][c] += v
                if c < 2:
                    nxt[b][c + 1] += v
        dp = nxt
    return sum(sum(row) for row in dp)
