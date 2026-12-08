def construct(grid):
    def build(r, c, size):
        if size == 1 or grid[r][c] == grid[r + size - 1][c + size - 1]:
            return Node(grid[r][c] == 1, True, None, None, None, None)
        h = size // 2
        return Node(False, False, build(r, c, h), build(r, c + h, h), build(r + h, c, h), build(r + h, c + h, h))

    return build(0, 0, len(grid))
