def fill_special_grid(n: int) -> list[list[int]]:
    size = 1 << n
    grid = [[0] * size for _ in range(size)]

    def fill(r, c, span, base):
        # Fill the square with top-left corner (r, c) using the values base to base + span * span - 1.
        if span == 1:
            grid[r][c] = base
            return
        half = span // 2
        block = half * half
        # The first value of each quarter, laid out as the quarters are.
        starts = [[base + 3 * block, base], [base + 2 * block, base + block]]
        fill(r, c + half, half, starts[0][1])
        fill(r + half, c + half, half, starts[1][1])
        fill(r + half, c, half, starts[1][0])
        fill(r, c, half, starts[0][0])

    fill(0, 0, size, 0)
    return grid
