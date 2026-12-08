def minimum_moves(grid: list[list[int]]) -> int:
    # Wrong on purpose: fills the empty cells in reading order, each taking the nearest spare stone still left.
    spare = []
    empty = []
    for r in range(3):
        for c in range(3):
            spare += [(r, c)] * (grid[r][c] - 1)
            if grid[r][c] == 0:
                empty.append((r, c))
    total = 0
    for er, ec in empty:
        j = min(range(len(spare)), key=lambda i: (abs(spare[i][0] - er) + abs(spare[i][1] - ec), i))
        sr, sc = spare.pop(j)
        total += abs(sr - er) + abs(sc - ec)
    return total
