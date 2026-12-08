def is_robot_bounded(instructions: str) -> bool:
    x = y = 0
    dx, dy = 0, 1  # facing north
    for _ in range(1000):
        for c in instructions:
            if c == "G":
                x += dx
                y += dy
            elif c == "L":
                dx, dy = -dy, dx
            else:
                dx, dy = dy, -dx
        if x == 0 and y == 0:
            return True
    return False
