def min_flips(mat: list[list[int]]) -> int:
    m, n = len(mat), len(mat[0])
    cells = m * n
    # Cell k is bit k, worth 2^k. effect[k] adds up the bits of every cell that pressing cell k flips.
    effect = []
    for i in range(m):
        for j in range(n):
            cell = i * n + j
            bits = 0
            for di, dj in ((0, 0), (1, 0), (-1, 0), (0, 1), (0, -1)):
                r, c = i + di, j + dj
                if 0 <= r < m and 0 <= c < n:
                    bits |= 1 << (r * n + c)
            effect.append(bits)
    # The 1s of the grid as one number, in the same bits.
    ones = 0
    for i in range(m):
        for j in range(n):
            if mat[i][j]:
                ones |= 1 << (i * n + j)
    best = -1
    # Two presses on one cell cancel out, so a cell is pressed once or not at all.
    # Each number below 2^cells is one set of cells to press.
    for presses in range(1 << cells):
        flipped = 0
        count = 0
        for k in range(cells):
            if presses >> k & 1:
                flipped ^= effect[k]
                count += 1
        # The set works when the cells it changes are exactly the 1s.
        if flipped == ones and (best == -1 or count < best):
            best = count
    return best
