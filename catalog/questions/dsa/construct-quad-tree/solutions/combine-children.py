def construct(grid):
    def build(r, c, size):
        if size == 1:
            return Node(grid[r][c] == 1, True, None, None, None, None)
        h = size // 2
        tl = build(r, c, h)
        tr = build(r, c + h, h)
        bl = build(r + h, c, h)
        br = build(r + h, c + h, h)
        quarters = [tl, tr, bl, br]
        if all(q.is_leaf for q in quarters) and all(q.val == tl.val for q in quarters):
            return Node(tl.val, True, None, None, None, None)
        return Node(False, False, tl, tr, bl, br)

    return build(0, 0, len(grid))
