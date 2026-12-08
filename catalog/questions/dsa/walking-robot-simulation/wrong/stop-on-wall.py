def robot_sim(commands: list[int], obstacles: list[list[int]]) -> int:
    # Wrong on purpose: the robot steps onto the wall before it notices it.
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
            for _ in range(cmd):
                x, y = x + dx, y + dy
                best = max(best, x * x + y * y)
                if (x, y) in walls:
                    break
    return best
