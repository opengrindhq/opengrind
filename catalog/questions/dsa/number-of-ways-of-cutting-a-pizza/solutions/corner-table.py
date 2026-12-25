def ways(pizza, k):
    MOD = 10**9 + 7
    rows, cols = len(pizza), len(pizza[0])
    # prefix[r][c] counts the apples in rows [0, r) and columns [0, c).
    prefix = [[0] * (cols + 1) for _ in range(rows + 1)]
    for r in range(rows):
        for c in range(cols):
            prefix[r + 1][c + 1] = prefix[r][c + 1] + prefix[r + 1][c] - prefix[r][c] + (pizza[r][c] == "A")

    def apples(r1, c1, r2, c2):
        # Apples in rows [r1, r2) and columns [c1, c2), from four boxes of prefix.
        return prefix[r2][c2] - prefix[r1][c2] - prefix[r2][c1] + prefix[r1][c1]

    # dp[p][r][c]: ways to cut the piece from row r, column c down to the bottom-right corner into p pieces.
    dp = [[[0] * cols for _ in range(rows)] for _ in range(k + 1)]
    for r in range(rows):
        for c in range(cols):
            held = apples(r, c, rows, cols)
            dp[1][r][c] = 1 if held > 0 else 0
    for p in range(2, k + 1):
        for r in range(rows):
            for c in range(cols):
                below = 0  # ways that start with a horizontal cut
                for x in range(r + 1, rows):
                    if apples(r, c, x, cols) > 0:
                        below += dp[p - 1][x][c]
                beside = 0  # ways that start with a vertical cut
                for y in range(c + 1, cols):
                    if apples(r, c, rows, y) > 0:
                        beside += dp[p - 1][r][y]
                total = below + beside
                dp[p][r][c] = total % MOD
    return dp[k][0][0]
