def minimum_moves(grid: list[list[int]]) -> int:
    spare = []  # one entry per extra stone, at the cell it sits in
    empty = []  # cells with no stone
    for r in range(3):
        for c in range(3):
            spare += [(r, c)] * (grid[r][c] - 1)
            if grid[r][c] == 0:
                empty.append((r, c))
    # best[mask]: fewest moves to fill the empty cells in mask with the first popcount(mask) spare stones.
    k = len(empty)
    best = [float("inf")] * (1 << k)
    best[0] = 0
    for mask in range(1 << k):
        if best[mask] == float("inf"):
            continue
        i = bin(mask).count("1")  # the next spare stone to place
        if i >= len(spare):
            continue
        for j in range(k):
            if mask & (1 << j):
                continue
            (sr, sc), (er, ec) = spare[i], empty[j]
            cost = best[mask] + abs(sr - er) + abs(sc - ec)
            nxt = mask | (1 << j)
            if cost < best[nxt]:
                best[nxt] = cost
    return int(best[(1 << k) - 1])
