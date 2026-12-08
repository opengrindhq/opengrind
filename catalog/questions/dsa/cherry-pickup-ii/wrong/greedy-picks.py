def cherry_pickup(grid: list[list[int]]) -> int:
    # Wrong on purpose: each robot greedily takes the richest cell it can reach.
    rows, cols = len(grid), len(grid[0])
    a, b = 0, cols - 1
    total = grid[0][a] + grid[0][b]
    for row in range(1, rows):
        def richest(col: int) -> int:
            reachable = [c for c in (col - 1, col, col + 1) if 0 <= c < cols]
            return max(reachable, key=lambda c: (grid[row][c], -c))

        na, nb = richest(a), richest(b)
        total += grid[row][na] if na == nb else grid[row][na] + grid[row][nb]
        a, b = na, nb
    return total
