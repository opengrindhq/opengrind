def is_self_crossing(distance: list[int]) -> bool:
    dirs = [(0, 1), (-1, 0), (0, -1), (1, 0)]
    x, y = 0, 0
    seen = {(0, 0)}
    for i, length in enumerate(distance):
        dx, dy = dirs[i % 4]
        for step in range(length):
            x += dx
            y += dy
            if (x, y) in seen:
                return True
            seen.add((x, y))
    return False
