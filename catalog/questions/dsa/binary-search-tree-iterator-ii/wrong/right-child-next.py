# Wrong on purpose: has_next is only true when the current node has a right child.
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
            current = stack.pop()
            self.values.append(current.val)
            self.has_right.append(current.right is not None)
            node = current.right
        self.pos = -1

    def has_next(self):
        if self.pos == -1:
            return len(self.values) > 0
        place = self.pos + 1
        return place < len(self.values) and self.has_right[self.pos]

    def next(self):
        self.pos += 1
        return self.values[self.pos]

    def has_prev(self):
        return self.pos >= 1

    def prev(self):
        self.pos -= 1
        return self.values[self.pos]
