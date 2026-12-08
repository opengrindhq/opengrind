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
            node = stack.pop()
            out.append(node.val)
            node = node.right
        return out

    def has_next(self):
        return self.pos + 1 < len(self._values())

    def next(self):
        self.pos += 1
        return self._values()[self.pos]

    def has_prev(self):
        return self.pos >= 1

    def prev(self):
        self.pos -= 1
        return self._values()[self.pos]
