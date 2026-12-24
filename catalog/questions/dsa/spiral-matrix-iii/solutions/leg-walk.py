def spiral_walk(rows: int, cols: int, r_start: int, c_start: int) -> list[list[int]]:
    # East, south, west, north: clockwise on screen, since rows grow downward.
    moves = [(0, 1), (1, 0), (0, -1), (-1, 0)]
    total = rows * cols
    row, col = r_start, c_start
    cells = [[row, col]]
    leg, turn = 1, 0
    while len(cells) < total:
        # Each leg length is used for two legs in a row.
        for _ in range(2):
            dr, dc = moves[turn]
            for _ in range(leg):
                row += dr
                col += dc
                inside = 0 <= row < rows and 0 <= col < cols
                if inside:
                    cells.append([row, col])
                    if len(cells) == total:
                        return cells
            turn = (turn + 1) % 4
        leg += 1
    return cells
