class FindElements:
    def __init__(self, root):
        # Wrong on purpose: the right child gets the left child's rule.
        self.values = set()
        stack = [(root, 0)]
        while stack:
            node, value = stack.pop()
            self.values.add(value)
            if node.left is not None:
                stack.append((node.left, 2 * value + 1))
            if node.right is not None:
                stack.append((node.right, 2 * value + 1))

    def find(self, target):
        return target in self.values
