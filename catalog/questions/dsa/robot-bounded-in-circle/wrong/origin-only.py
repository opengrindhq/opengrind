def is_robot_bounded(instructions: str) -> bool:
    # Wrong on purpose: only checks whether one pass brings the robot back to the origin.
    x = y = 0
    dx, dy = 0, 1
    for c in instructions:
        if c == "G":
            x += dx
            y += dy
        elif c == "L":
            dx, dy = -dy, dx
        else:
            dx, dy = dy, -dx
    return x == 0 and y == 0
