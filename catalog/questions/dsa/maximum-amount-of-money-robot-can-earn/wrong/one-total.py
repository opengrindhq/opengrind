def maximum_amount(coins: list[list[int]]) -> int:
    # Wrong on purpose: each cell keeps only its largest total, so a smaller total with a tool still left is lost.
    m, n = len(coins), len(coins[0])
    kept = [[0] * n for _ in range(m)]
    used = [[0] * n for _ in range(m)]
    for i in range(m):
        for j in range(n):
            v = coins[i][j]
            ways = []
            if i > 0:
                ways.append((kept[i - 1][j], -used[i - 1][j]))
            if j > 0:
                ways.append((kept[i][j - 1], -used[i][j - 1]))
            # The larger total coming in, and on a tie the one with fewer tools used.
            arrive, spent = max(ways) if ways else (0, 0)
            tools = -spent
            if v < 0 and tools < 2:
                total, tools = arrive, tools + 1
            else:
                total = arrive + v
            kept[i][j] = total
            used[i][j] = tools
    return kept[m - 1][n - 1]
