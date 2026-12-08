def find_ball(grid):
    # Wrong on purpose: a ball sent past the left wall is never stopped, so column -1 is read as the far end.
    rows, cols = len(grid), len(grid[0])
    answer = []
    for start in range(cols):
        col = start
        for row in range(rows):
            step = grid[row][col]
            nxt = col + step
            if nxt >= cols or grid[row][nxt] != step:
                col = -1
                break
            col = nxt
        answer.append(col)
    return answer
