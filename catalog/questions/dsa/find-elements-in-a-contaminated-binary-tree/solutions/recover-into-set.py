class FindElements:
    def __init__(self, root):
        # Every value in the tree, recovered once when the object is built.
        self.values = set()
        self.recover(root, 0)

    def recover(self, node, value):
        if node is None:
            return
        self.values.add(value)
        self.recover(node.left, 2 * value + 1)
        self.recover(node.right, 2 * value + 2)

    def find(self, target):
        return target in self.values
