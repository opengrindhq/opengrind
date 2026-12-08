class BSTIterator:
    # Wrong on purpose: after a node is returned, the left path of its right child is never pushed.
    def __init__(self, root):
        self.stack = []
        node = root
        while node is not None:
            self.stack.append(node)
            node = node.left

    def next(self):
        node = self.stack.pop()
        return node.val

    def has_next(self):
        return len(self.stack) > 0
