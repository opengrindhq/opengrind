class FindElements:
    def __init__(self, root):
        # Wrong on purpose: a missing left child also ends the walk, so the right subtree is lost.
        self.values = set()
        self._walk(root, 0)

    def _walk(self, node, value):
        if node is None:
            return
        self.values.add(value)
        if node.left is None:
            return
        self._walk(node.left, 2 * value + 1)
        self._walk(node.right, 2 * value + 2)

    def find(self, target):
        return target in self.values
