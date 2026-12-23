class BSTIterator:
    def __init__(self, root):
        # One in-order walk, kept as a list. In a search tree this list is already ascending.
        self.values = []
        self.pos = 0
        stack = []
        node = root
        while stack or node is not None:
            while node is not None:
                stack.append(node)
                node = node.left
            current = stack.pop()
            self.values.append(current.val)
            node = current.right

    def next(self):
        self.pos += 1
        return self.values[self.pos - 1]

    def has_next(self):
        return self.pos < len(self.values)
