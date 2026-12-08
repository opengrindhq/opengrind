def construct2_d_array(original: list[int], m: int, n: int) -> list[list[int]]:
    # Wrong on purpose: fills the grid down the columns instead of across the rows.
    if len(original) != m * n:
        return []
    grid = [[0] * n for _ in range(m)]
    for k, value in enumerate(original):
        grid[k % m][k // m] = value
    return grid
