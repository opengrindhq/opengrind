def max_coins(grid: list[list[int]]) -> int:
    # Wrong on purpose: keeps taking the most valuable coin that touches nothing picked so far.
    columns = len(grid[0])
    coins = [(max(grid[0][j], grid[1][j]), j) for j in range(columns)]
    used = [False] * (columns + 2)
    total = 0
    for value, j in sorted(coins, key=lambda pair: (-pair[0], pair[1])):
        if not (used[j] or used[j + 1] or used[j + 2]):
            used[j + 1] = True
            total += value
    return total
