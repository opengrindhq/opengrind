def can_reach(grid: list[list[int]], x: int, y: int) -> bool:
    n = len(grid)
    reach = [[False] * n for _ in range(n)]
    for r in range(n):
        for c in range(n):
            if grid[r][c] == 0:
                continue  # an obstacle: the robot can never stand here
            if r == 0 and c == 0:
                reach[r][c] = True  # the start: the robot is already here
                continue
            above = r > 0 and reach[r - 1][c]  # can it arrive with a move down?
            left = c > 0 and reach[r][c - 1]  # can it arrive with a move right?
            reach[r][c] = above or left
    return reach[x][y]
