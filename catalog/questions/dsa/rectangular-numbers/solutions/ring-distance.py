def build_pattern(n: int) -> list[list[int]]:
    size = 2 * n - 1
    grid = []
    for i in range(size):
        row = []
        for j in range(size):
            steps = min(i, j, size - 1 - i, size - 1 - j)
            row.append(n - steps)
        grid.append(row)
    return grid
