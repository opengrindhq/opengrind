def print_tree(root):
    # Wrong on purpose: each child is spaced by its parent's own branch height, not the whole tree's.
    def height(node):
        return -1 if node is None else 1 + max(height(node.left), height(node.right))

    h = height(root)
    cols = 2 ** (h + 1) - 1
    grid = [[""] * cols for _ in range(h + 1)]

    def place(node, row, col):
        grid[row][col] = str(node.val)
        step = 2 ** (height(node) - 1)
        if node.left is not None:
            place(node.left, row + 1, col - step)
        if node.right is not None:
            place(node.right, row + 1, col + step)

    place(root, 0, 2 ** h - 1)
    return grid
