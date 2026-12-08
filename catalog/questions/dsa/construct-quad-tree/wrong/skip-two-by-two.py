def construct(grid):
    def uniform(r, c, size):
        v = grid[r][c]
        return all(grid[i][j] == v for i in range(r, r + size) for j in range(c, c + size))

    def build(r, c, size):
        if size == 1 or (size > 2 and uniform(r, c, size)):
            return Node(grid[r][c] == 1, True, None, None, None, None)
        h = size // 2
        return Node(False, False, build(r, c, h), build(r, c + h, h), build(r + h, c, h), build(r + h, c + h, h))

    return build(0, 0, len(grid))
