def print_tree(root):
    def height(node):
        if node is None:
            return -1
        return 1 + max(height(node.left), height(node.right))

    h = height(root)
    cols = 2 ** (h + 1) - 1
    grid = [[""] * cols for _ in range(h + 1)]

    def place(node, row, col):
        grid[row][col] = str(node.val)
        if node.left is None and node.right is None:
            return
        # The step halves with each row down, so sibling subtrees never overlap.
        step = 2 ** (h - row - 1)
        if node.left is not None:
            place(node.left, row + 1, col - step)
        if node.right is not None:
            place(node.right, row + 1, col + step)

    place(root, 0, 2 ** h - 1)
    return grid
