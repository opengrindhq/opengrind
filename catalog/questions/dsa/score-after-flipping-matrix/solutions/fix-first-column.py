def matrix_score(grid):
    m, n = len(grid), len(grid[0])
    # A row that starts with 0 is flipped, so the first column becomes all ones.
    flip = [1 if row[0] == 0 else 0 for row in grid]
    total = 0
    for j in range(n):
        ones = sum(grid[i][j] ^ flip[i] for i in range(m))
        # Flipping the whole column turns its ones into zeros, so keep whichever side has more ones.
        ones = max(ones, m - ones)
        total += ones << (n - 1 - j)
    return total
