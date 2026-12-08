def robot_sim(commands: list[int], obstacles: list[list[int]]) -> int:
    # Wrong on purpose: only the last cell of each move is checked for a wall.
    walls = {(x, y) for x, y in obstacles}
    dx, dy = 0, 1
    x = y = 0
    best = 0
    for cmd in commands:
        if cmd == -2:
            dx, dy = -dy, dx
        elif cmd == -1:
            dx, dy = dy, -dx
        else:
            nx, ny = x + dx * cmd, y + dy * cmd
            if (nx, ny) not in walls:
                x, y = nx, ny
            best = max(best, x * x + y * y)
    return best
