def find_bottom_left_value(root):
    row = [root]
    while True:
        below = []
        for node in row:
            if node.left is not None:
                below.append(node.left)
            if node.right is not None:
                below.append(node.right)
        if not below:
            return row[0].val
        row = below
