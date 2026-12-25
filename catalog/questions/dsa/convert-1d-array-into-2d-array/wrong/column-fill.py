def construct2_d_array(original: list[int], m: int, n: int) -> list[list[int]]:
    # Wrong on purpose: fills the grid down the columns instead of across the rows.
    if len(original) != m * n:
        return []
    grid = [[0] * n for _ in range(m)]
    for k, value in enumerate(original):
        row = k % m
        col = k // m
        grid[row][col] = value
    return grid
