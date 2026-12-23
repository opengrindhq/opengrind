def cherry_pickup(grid: list[list[int]]) -> int:
    rows, cols = len(grid), len(grid[0])
    unreachable = -1  # cherry totals are never negative, so -1 cannot be a real total
    # best[a][b]: most cherries with the robots in columns a and b on the current row
    best = [[unreachable] * cols for _ in range(cols)]
    start = grid[0][0] + grid[0][cols - 1]
    best[0][cols - 1] = start
    for row in range(1, rows):
        filled = [[unreachable] * cols for _ in range(cols)]
        for a in range(cols):
            a_from, a_to = max(0, a - 1), min(cols - 1, a + 1)
            for b in range(cols):
                b_from, b_to = max(0, b - 1), min(cols - 1, b + 1)
                prev = max(best[x][y]
                           for x in range(a_from, a_to + 1)
                           for y in range(b_from, b_to + 1))
                if prev == unreachable:
                    continue
                gain = grid[row][a] if a == b else grid[row][a] + grid[row][b]
                total = prev + gain
                filled[a][b] = total
        best = filled
    return max(max(line) for line in best)
