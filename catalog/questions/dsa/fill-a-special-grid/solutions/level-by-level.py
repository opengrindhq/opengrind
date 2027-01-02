def fill_special_grid(n: int) -> list[list[int]]:
    size = 1 << n
    grid = [[0] * size for _ in range(size)]
    span = size
    while span > 1:
        half = span // 2
        block = half * half
        # What a cell gains for the quarter it is in, in every square of side span.
        adds = [[3 * block, 0], [2 * block, block]]
        for r in range(size):
            down = r // half % 2  # 0 in the top half of its square, 1 in the bottom half
            gains = adds[down]
            for c in range(size):
                grid[r][c] += gains[c // half % 2]
        span = half
    return grid
