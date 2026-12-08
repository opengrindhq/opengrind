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
        fill(r, c + half, half, base)
        fill(r + half, c + half, half, base + block)
        fill(r + half, c, half, base + 2 * block)
        fill(r, c, half, base + 3 * block)

    fill(0, 0, size, 0)
    return grid
