# Wrong on purpose: has_next only looks for a next value when the current node has a right child.
class BSTIterator:
    def __init__(self, root):
        self.values = []
        self.has_right = []
        stack = []
        node = root
        while stack or node:
            while node:
                stack.append(node)
                node = node.left
            node = stack.pop()
            self.values.append(node.val)
            self.has_right.append(node.right is not None)
            node = node.right
        self.pos = -1

    def has_next(self):
        if self.pos == -1:
            return len(self.values) > 0
        return self.pos + 1 < len(self.values) and self.has_right[self.pos]

    def next(self):
        self.pos += 1
        return self.values[self.pos]

    def has_prev(self):
        return self.pos >= 1

    def prev(self):
        self.pos -= 1
        return self.values[self.pos]
