def is_path_crossing(path: str) -> bool:
    steps = {"N": (0, 1), "S": (0, -1), "E": (1, 0), "W": (-1, 0)}
    x, y = 0, 0
    visited = [(0, 0)]
    for move in path:
        dx, dy = steps[move]
        x += dx
        y += dy
        for j in range(len(visited)):
            if visited[j] == (x, y):
                return True
        visited.append((x, y))
    return False
