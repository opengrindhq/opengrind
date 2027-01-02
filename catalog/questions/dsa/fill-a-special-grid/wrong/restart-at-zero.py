def fill_special_grid(n: int) -> list[list[int]]:
    # Wrong on purpose: each square counts from 0 again instead of from its own first value.
    size = 1 << n
    grid = [[0] * size for _ in range(size)]

    def fill(r, c, span, base):
        if span == 1:
            grid[r][c] = base
            return
        half = span // 2
        block = half * half
        fill(r, c + half, half, 0)
        fill(r + half, c + half, half, block)
        fill(r + half, c, half, 2 * block)
        fill(r, c, half, 3 * block)

    fill(0, 0, size, 0)
    return grid
