def min_push_box(grid: list[list[str]]) -> int:
    rows, cols = len(grid), len(grid[0])
    cells = rows * cols
    is_open = [False] * cells
    start = box = target = 0
    for r in range(rows):
        for c in range(cols):
            i = r * cols + c
            ch = grid[r][c]
            is_open[i] = ch != "#"
            if ch == "S":
                start = i
            elif ch == "B":
                box = i
            elif ch == "T":
                target = i
    # beside[i][k] is the cell next to i in direction k (up, down, left, right), or -1 past the edge.
    beside = [[-1] * 4 for _ in range(cells)]
    for i in range(cells):
        r, c = divmod(i, cols)
        for k, (dr, dc) in enumerate(((-1, 0), (1, 0), (0, -1), (0, 1))):
            if 0 <= r + dr < rows and 0 <= c + dc < cols:
                beside[i][k] = i + dr * cols + dc
    # A state is box * cells + player. Walking keeps the level, a push starts the next one.
    seen = [False] * (cells * cells)
    level = [box * cells + start]
    pushes = 0
    while level:
        upcoming = []
        i = 0
        while i < len(level):
            s = level[i]
            i += 1
            if seen[s]:
                continue
            seen[s] = True
            b, p = divmod(s, cells)
            if b == target:
                return pushes
            for k in range(4):
                q = beside[p][k]
                if q < 0 or not is_open[q]:
                    continue
                if q != b:
                    level.append(b * cells + q)
                else:
                    nb = beside[b][k]
                    if nb >= 0 and is_open[nb]:
                        upcoming.append(nb * cells + b)
        level = upcoming
        pushes += 1
    return -1
