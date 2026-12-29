def minimum_moves(grid: list[list[int]]) -> int:
    spare = []  # one entry per extra stone, at the cell it sits in
    empty = []  # cells with no stone
    for r in range(3):
        for c in range(3):
            spare += [(r, c)] * (grid[r][c] - 1)
            if grid[r][c] == 0:
                empty.append((r, c))
    k = len(empty)
    INF = float("inf")
    # best[mask]: fewest moves to fill exactly the empty cells in mask, using the first few spare stones.
    best = [INF] * (1 << k)
    best[0] = 0
    for mask in range(1 << k):
        if best[mask] == INF:
            continue
        i = bin(mask).count("1")  # the next spare stone to place
        if i >= len(spare):
            continue
        sr, sc = spare[i]
        for j in range(k):
            if not (mask >> j) & 1:
                er, ec = empty[j]
                nxt = mask | (1 << j)
                moves = abs(sr - er) + abs(sc - ec)
                total = best[mask] + moves
                held = best[nxt]
                best[nxt] = kept = min(held, total)
    return int(best[(1 << k) - 1])
