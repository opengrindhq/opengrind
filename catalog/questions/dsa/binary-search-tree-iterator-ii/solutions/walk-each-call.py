class BSTIterator:
    def __init__(self, root):
        self.root = root
        self.pos = -1

    def _values(self):
        out = []
        stack = []
        node = self.root
        while stack or node:
            while node:
                stack.append(node)
                node = node.left
            current = stack.pop()
            out.append(current.val)
            node = current.right
        return out

    def has_next(self):
        values = self._values()
        return self.pos + 1 < len(values)

    def next(self):
        self.pos += 1
        values = self._values()
        return values[self.pos]

    def has_prev(self):
        return self.pos >= 1

    def prev(self):
        self.pos -= 1
        values = self._values()
        return values[self.pos]
