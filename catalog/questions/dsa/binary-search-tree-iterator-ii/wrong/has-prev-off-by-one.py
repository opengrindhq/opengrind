# Wrong on purpose: has_prev counts the first value as having something before it.
class BSTIterator:
    def __init__(self, root):
        self.values = []
        stack = []
        node = root
        while stack or node:
            while node:
                stack.append(node)
                node = node.left
            current = stack.pop()
            self.values.append(current.val)
            node = current.right
        self.pos = -1

    def has_next(self):
        return self.pos + 1 < len(self.values)

    def next(self):
        self.pos += 1
        return self.values[self.pos]

    def has_prev(self):
        return self.pos >= 0

    def prev(self):
        self.pos -= 1
        return self.values[self.pos]
