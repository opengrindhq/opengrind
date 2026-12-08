def find_ball(grid):
    # Wrong on purpose: only the side walls stop a ball, never the mirror beside it.
    rows, cols = len(grid), len(grid[0])
    answer = []
    for start in range(cols):
        col = start
        for row in range(rows):
            nxt = col + grid[row][col]
            if nxt < 0 or nxt >= cols:
                col = -1
                break
            col = nxt
        answer.append(col)
    return answer
