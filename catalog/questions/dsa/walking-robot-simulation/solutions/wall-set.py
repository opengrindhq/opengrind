def robot_sim(commands: list[int], obstacles: list[list[int]]) -> int:
    walls = {(x, y) for x, y in obstacles}
    dx, dy = 0, 1  # facing north
    x = y = 0
    best = 0
    for cmd in commands:
        if cmd == -2:  # turn left
            dx, dy = -dy, dx
        elif cmd == -1:  # turn right
            dx, dy = dy, -dx
        else:
            for step in range(cmd):
                nx, ny = x + dx, y + dy
                if (nx, ny) in walls:
                    break
                x, y = nx, ny
                dist = x * x + y * y
                best = max(best, dist)
    return best
