def matrix_score(grid):
    m, n = len(grid), len(grid[0])
    flip = []
    for i in range(m):
        row = grid[i]
        # A row that starts with 0 is flipped, so the first column becomes all ones.
        flip.append(1 if row[0] == 0 else 0)
    total = 0
    for j in range(n):
        as_is = sum(grid[i][j] ^ flip[i] for i in range(m))
        if_flipped = m - as_is
        # Flipping the whole column turns its ones into zeros, so keep whichever side has more ones.
        ones = max(as_is, if_flipped)
        place = 1 << (n - 1 - j)
        gain = ones * place
        total += gain
    return total
