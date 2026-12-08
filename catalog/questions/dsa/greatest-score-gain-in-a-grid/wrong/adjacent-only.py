def greatest_score_gain(grid: list[list[int]]) -> int:
    # Wrong on purpose: compares each cell only with the neighbours directly above and to the left.
    m, n = len(grid), len(grid[0])
    best = None
    for i in range(m):
        for j in range(n):
            neighbours = []
            if i > 0:
                neighbours.append(grid[i - 1][j])
            if j > 0:
                neighbours.append(grid[i][j - 1])
            if neighbours:
                gain = grid[i][j] - min(neighbours)
                best = gain if best is None else max(best, gain)
    return best
