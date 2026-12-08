def spiral_walk(rows: int, cols: int, r_start: int, c_start: int) -> list[list[int]]:
    # Wrong on purpose: the walk stops at the first step outside the grid.
    moves = [(0, 1), (1, 0), (0, -1), (-1, 0)]
    total = rows * cols
    row, col = r_start, c_start
    cells = [[row, col]]
    leg, turn = 1, 0
    while len(cells) < total:
        for _ in range(2):
            dr, dc = moves[turn]
            for _ in range(leg):
                row += dr
                col += dc
                if not (0 <= row < rows and 0 <= col < cols):
                    return cells
                cells.append([row, col])
                if len(cells) == total:
                    return cells
            turn = (turn + 1) % 4
        leg += 1
    return cells
