def find_ball(grid):
    # Wrong on purpose: the last row is never checked, so a ball that reaches it is reported as leaving.
    rows, cols = len(grid), len(grid[0])
    answer = []
    for start in range(cols):
        col = start
        for row in range(rows - 1):
            step = grid[row][col]
            nxt = col + step
            if nxt < 0 or nxt >= cols or grid[row][nxt] != step:
                col = -1
                break
            col = nxt
        answer.append(col)
    return answer
