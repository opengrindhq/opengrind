def cherry_pickup(grid: list[list[int]]) -> int:
    rows, cols = len(grid), len(grid[0])
    unreachable = -1  # cherry totals are never negative, so -1 cannot be a real total
    # best[a][b]: most cherries with the robots in columns a and b on the current row
    best = [[unreachable] * cols for _ in range(cols)]
    best[0][cols - 1] = grid[0][0] + grid[0][cols - 1]
    for row in range(1, rows):
        new = [[unreachable] * cols for _ in range(cols)]
        for a in range(cols):
            for b in range(cols):
                prev = max(best[x][y]
                           for x in (a - 1, a, a + 1) if 0 <= x < cols
                           for y in (b - 1, b, b + 1) if 0 <= y < cols)
                if prev == unreachable:
                    continue
                gain = grid[row][a] if a == b else grid[row][a] + grid[row][b]
                new[a][b] = prev + gain
        best = new
    return max(max(line) for line in best)
