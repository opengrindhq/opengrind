def min_push_box(grid: list[list[str]]) -> int:
    rows, cols = len(grid), len(grid[0])
    where = {grid[r][c]: (r, c) for r in range(rows) for c in range(cols)}   # S, B and T each appear once
    start, box, target = where["S"], where["B"], where["T"]
    is_open = {(r, c) for r in range(rows) for c in range(cols) if grid[r][c] != "#"}
    # fewest[box_r][box_c][r][c]: the pushes made when the box and the player first stand on those two cells, or -1.
    fewest = [[[[-1] * cols for _ in range(rows)] for _ in range(cols)] for _ in range(rows)]
    # A state is the box's cell and the player's cell. Walking keeps the level, a push starts the next one.
    level = [(*box, *start)]
    pushes = 0
    while level:
        upcoming = []
        for box_r, box_c, r, c in level:   # level grows as the player walks
            if fewest[box_r][box_c][r][c] >= 0:
                continue
            fewest[box_r][box_c][r][c] = pushes
            if (box_r, box_c) == target:
                return pushes
            level += [(box_r, box_c, nr, nc) for nr, nc in ((r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1))
                      if (nr, nc) in is_open and (nr, nc) != (box_r, box_c) and fewest[box_r][box_c][nr][nc] < 0]
            if abs(box_r - r) + abs(box_c - c) == 1:   # the player can step into the box
                slide_r, slide_c = 2 * box_r - r, 2 * box_c - c   # the cell on the far side of the box
                if (slide_r, slide_c) in is_open:
                    upcoming.append((slide_r, slide_c, box_r, box_c))
        level = upcoming
        pushes += 1
    return -1
