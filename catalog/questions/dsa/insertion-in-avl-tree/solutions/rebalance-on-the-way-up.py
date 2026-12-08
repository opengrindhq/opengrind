def build_avl(values: list[int]):
    heights = {}

    def height(node):
        return heights[id(node)] if node is not None else 0

    def update(node):
        heights[id(node)] = 1 + max(height(node.left), height(node.right))

    def rotate_right(y):
        x = y.left
        y.left = x.right
        x.right = y
        update(y)
        update(x)
        return x

    def rotate_left(x):
        y = x.right
        x.right = y.left
        y.left = x
        update(x)
        update(y)
        return y

    def insert(node, value):
        if node is None:
            leaf = TreeNode(value, None, None)
            heights[id(leaf)] = 1
            return leaf
        if value < node.val:
            node.left = insert(node.left, value)
        else:
            node.right = insert(node.right, value)
        update(node)
        balance = height(node.left) - height(node.right)
        if balance > 1:
            if value < node.left.val:
                return rotate_right(node)
            node.left = rotate_left(node.left)
            return rotate_right(node)
        if balance < -1:
            if value >= node.right.val:
                return rotate_left(node)
            node.right = rotate_right(node.right)
            return rotate_left(node)
        return node

    root = None
    for value in values:
        root = insert(root, value)
    return root
