def robot_sim(commands: list[int], obstacles: list[list[int]]) -> int:
    dx, dy = 0, 1  # facing north
    x = y = 0
    best = 0
    for cmd in commands:
        if cmd == -2:
            dx, dy = -dy, dx
        elif cmd == -1:
            dx, dy = dy, -dx
        else:
            for step in range(cmd):
                nx, ny = x + dx, y + dy
                if [nx, ny] in obstacles:
                    break
                x, y = nx, ny
                dist = x * x + y * y
                best = max(best, dist)
    return best
