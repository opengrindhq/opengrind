def construct(grid):
    def scan(r, c, size):
        first = grid[r][c]
        for i in range(r, r + size):
            for j in range(c, c + size):
                if grid[i][j] != first:
                    return False
        return True

    def build(r, c, size):
        uniform = scan(r, c, size)
        if uniform:
            return Node(grid[r][c], True, None, None, None, None)
        h = size // 2
        tl = build(r, c, h)
        tr = build(r, c + h, h)
        bl = build(r + h, c, h)
        br = build(r + h, c + h, h)
        return Node(0, False, tl, tr, bl, br)

    return build(0, 0, len(grid))
