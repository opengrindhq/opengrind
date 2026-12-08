def find_ball(grid: list[list[int]]) -> list[int]:
    rows, cols = len(grid), len(grid[0])
    answer = []
    for start in range(cols):
        col = start
        for row in range(rows):
            step = grid[row][col]
            nxt = col + step
            # Stuck: the ball would leave past a side wall, or the mirror it enters sends it straight back.
            if nxt < 0 or nxt >= cols or grid[row][nxt] != step:
                col = -1
                break
            col = nxt
        answer.append(col)
    return answer
