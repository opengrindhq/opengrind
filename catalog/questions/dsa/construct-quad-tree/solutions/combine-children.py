def construct(grid):
    def build(r, c, size):
        if size == 1:
            return Node(grid[r][c], True, None, None, None, None)
        h = size // 2
        tl = build(r, c, h)
        tr = build(r, c + h, h)
        bl = build(r + h, c, h)
        br = build(r + h, c + h, h)
        leaves = tl.is_leaf and tr.is_leaf and bl.is_leaf and br.is_leaf
        uniform = leaves and tl.val == tr.val == bl.val == br.val
        if uniform:
            node = Node(tl.val, True, None, None, None, None)
        else:
            node = Node(0, False, tl, tr, bl, br)
        return node

    return build(0, 0, len(grid))
