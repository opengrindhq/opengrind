def logical_or(tree1, tree2):
    def height(node):
        if node.is_leaf:
            return 0
        return 1 + max(height(c) for c in (node.top_left, node.top_right, node.bottom_left, node.bottom_right))

    side = 2 ** max(height(tree1), height(tree2))
    grid = [[False] * side for _ in range(side)]

    def paint(node, size, row, col):
        if node.is_leaf:
            if node.val:
                for r in range(row, row + size):
                    for c in range(col, col + size):
                        grid[r][c] = True
            return
        half = size // 2
        paint(node.top_left, half, row, col)
        paint(node.top_right, half, row, col + half)
        paint(node.bottom_left, half, row + half, col)
        paint(node.bottom_right, half, row + half, col + half)

    paint(tree1, side, 0, 0)
    paint(tree2, side, 0, 0)

    def build(row, col, size):
        value = grid[row][col]
        if all(grid[r][c] == value for r in range(row, row + size) for c in range(col, col + size)):
            return Node(value, True)
        half = size // 2
        return Node(False, False, build(row, col, half), build(row, col + half, half),
                    build(row + half, col, half), build(row + half, col + half, half))

    return build(0, 0, side)
