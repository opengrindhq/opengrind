def min_flips(mat: list[list[int]]) -> int:
    m, n = len(mat), len(mat[0])
    cells = m * n
    # Bit k stands for cell k. effect[k] has the bits of every cell that pressing cell k flips.
    effect = []
    for i in range(m):
        for j in range(n):
            bits = 0
            for di, dj in ((0, 0), (1, 0), (-1, 0), (0, 1), (0, -1)):
                r, c = i + di, j + dj
                if 0 <= r < m and 0 <= c < n:
                    bits |= 1 << (r * n + c)
            effect.append(bits)
    ones = 0
    for i in range(m):
        for j in range(n):
            if mat[i][j]:
                ones |= 1 << (i * n + j)
    best = -1
    for presses in range(1 << cells):
        flipped = 0
        count = 0
        for k in range(cells):
            if presses >> k & 1:
                flipped ^= effect[k]
                count += 1
        # Pressing a cell twice cancels out, so each cell is pressed once or not at all.
        if flipped == ones and (best == -1 or count < best):
            best = count
    return best
