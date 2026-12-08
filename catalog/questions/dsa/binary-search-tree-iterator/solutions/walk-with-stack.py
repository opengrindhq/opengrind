class BSTIterator:
    def __init__(self, root):
        self.stack = []  # nodes still waiting to be returned; the top is the next value
        self._push_left(root)

    def _push_left(self, node):
        while node is not None:
            self.stack.append(node)
            node = node.left

    def next(self):
        node = self.stack.pop()
        self._push_left(node.right)
        return node.val

    def has_next(self):
        return len(self.stack) > 0
