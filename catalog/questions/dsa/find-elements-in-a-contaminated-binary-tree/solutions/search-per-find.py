class FindElements:
    def __init__(self, root):
        self.root = root

    def find(self, target):
        # Walk the whole tree for every call, passing each node's value down from its parent.
        stack = [(self.root, 0)]
        while stack:
            node, value = stack.pop()
            if value == target:
                return True
            if node.left is not None:
                stack.append((node.left, 2 * value + 1))
            if node.right is not None:
                stack.append((node.right, 2 * value + 2))
        return False
