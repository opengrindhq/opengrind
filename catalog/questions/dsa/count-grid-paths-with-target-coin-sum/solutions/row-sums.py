def count_paths(grid: list[list[int]], k: int) -> int:
    MOD = 1_000_000_007
    n, m = len(grid), len(grid[0])
    nobody = [0] * (k + 1)
    above_row = [[0] * (k + 1) for _ in range(m)]
    for i in range(n):
        # row[j][total] is how many paths reach cell (i, j) with exactly that many coins.
        row = [[0] * (k + 1) for _ in range(m)]
        for j in range(m):
            coins = grid[i][j]
            boxes = row[j]
            if i == 0 and j == 0:
                if coins <= k:
                    boxes[coins] = 1
                continue
            above = above_row[j]  # all zeros in the first row
            left = row[j - 1] if j > 0 else nobody
            # Totals above k have no box: coins are never negative, so they can't come back down.
            for total in range(coins, k + 1):
                before = total - coins
                boxes[total] = (above[before] + left[before]) % MOD
        above_row = row
    return above_row[m - 1][k]
