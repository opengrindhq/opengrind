def is_robot_bounded(instructions: str) -> bool:
    x = y = 0
    dx, dy = 0, 1  # facing north
    for c in instructions:
        if c == "G":
            x += dx
            y += dy
        elif c == "L":
            dx, dy = -dy, dx
        else:
            dx, dy = dy, -dx
    # Back at the start, or facing another way: either way the path cannot run off to infinity.
    return (x == 0 and y == 0) or (dx, dy) != (0, 1)
