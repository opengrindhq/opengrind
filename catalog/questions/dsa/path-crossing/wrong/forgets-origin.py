def is_path_crossing(path: str) -> bool:
    # Wrong on purpose: the starting square is never remembered.
    steps = {"N": (0, 1), "S": (0, -1), "E": (1, 0), "W": (-1, 0)}
    x, y = 0, 0
    visited = set()
    for move in path:
        dx, dy = steps[move]
        x += dx
        y += dy
        if (x, y) in visited:
            return True
        visited.add((x, y))
    return False
