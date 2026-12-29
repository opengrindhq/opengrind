def minimum_moves(grid: list[list[int]]) -> int:
    # Wrong on purpose: fills the empty cells in reading order, each taking the nearest spare stone still left.
    spare = []
    empty = []
    for r in range(3):
        for c in range(3):
            spare += [(r, c)] * (grid[r][c] - 1)
            if grid[r][c] == 0:
                empty.append((r, c))
    used = [False] * len(spare)
    total = 0
    for j in range(len(empty)):
        er, ec = empty[j]
        gaps = [abs(sr - er) + abs(sc - ec) for sr, sc in spare]
        left = [i for i in range(len(spare)) if not used[i]]
        i = min(left, key=lambda s: (gaps[s], s))
        pr, pc = spare[i]
        moves = gaps[i]
        used[i] = True
        total += moves
    return total
