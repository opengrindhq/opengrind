def construct2_d_array(original: list[int], m: int, n: int) -> list[list[int]]:
    # Wrong on purpose: only checks that there are enough elements, so extra ones are left out without a word.
    if len(original) < m * n:
        return []
    grid = [[0] * n for _ in range(m)]
    for k in range(m * n):
        row = k // n
        col = k % n
        grid[row][col] = original[k]
    return grid
