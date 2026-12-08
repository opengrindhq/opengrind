class BSTIterator:
    # Wrong on purpose: the values are collected in pre-order, so each node comes before its left subtree.
    def __init__(self, root):
        self.values = []
        self.pos = 0
        stack = [root] if root is not None else []
        while stack:
            node = stack.pop()
            self.values.append(node.val)
            if node.right is not None:
                stack.append(node.right)
            if node.left is not None:
                stack.append(node.left)

    def next(self):
        self.pos += 1
        return self.values[self.pos - 1]

    def has_next(self):
        return self.pos < len(self.values)
