def spiral_walk(rows: int, cols: int, r_start: int, c_start: int) -> list[list[int]]:
    # Wrong on purpose: every turn makes the next leg one step longer, not every second turn.
    moves = [(0, 1), (1, 0), (0, -1), (-1, 0)]
    total = rows * cols
    row, col = r_start, c_start
    cells = [[row, col]]
    leg, turn = 1, 0
    while len(cells) < total:
        dr, dc = moves[turn % 4]
        for _ in range(leg):
            row += dr
            col += dc
            if 0 <= row < rows and 0 <= col < cols:
                cells.append([row, col])
                if len(cells) == total:
                    return cells
        turn += 1
        leg += 1
    return cells
