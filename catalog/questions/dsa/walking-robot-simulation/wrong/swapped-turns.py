def robot_sim(commands: list[int], obstacles: list[list[int]]) -> int:
    # Wrong on purpose: -2 and -1 are swapped.
    walls = {(x, y) for x, y in obstacles}
    dx, dy = 0, 1
    x = y = 0
    best = 0
    for cmd in commands:
        if cmd == -1:
            dx, dy = -dy, dx
        elif cmd == -2:
            dx, dy = dy, -dx
        else:
            for _ in range(cmd):
                nx, ny = x + dx, y + dy
                if (nx, ny) in walls:
                    break
                x, y = nx, ny
                best = max(best, x * x + y * y)
    return best
