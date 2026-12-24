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
    home = x == 0 and y == 0
    turned = (dx, dy) != (0, 1)
    # Either one is enough: the passes that follow bring the robot back to the start.
    return home or turned
