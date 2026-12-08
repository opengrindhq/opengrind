def nearest_exit(maze: list[list[str]], entrance: list[int]) -> int:
    # Wrong on purpose: the exit closest as the crow flies is taken, and walls are ignored.
    rows, cols = len(maze), len(maze[0])
    best = -1
    for r in range(rows):
        for c in range(cols):
            if (r, c) != (entrance[0], entrance[1]) and maze[r][c] == "." and (r in (0, rows - 1) or c in (0, cols - 1)):
                distance = abs(r - entrance[0]) + abs(c - entrance[1])
                if best == -1 or distance < best:
                    best = distance
    return best
