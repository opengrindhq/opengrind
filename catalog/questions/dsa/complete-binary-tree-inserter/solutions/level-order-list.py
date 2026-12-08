class CBTInserter:
    def __init__(self, root: TreeNode):
        self.root = root
        self.nodes = [root]
        for node in self.nodes:
            for child in (node.left, node.right):
                if child is not None:
                    self.nodes.append(child)

    def insert(self, val: int) -> int:
        child = TreeNode(val, None, None)
        parent = self.nodes[(len(self.nodes) - 1) // 2]
        if parent.left is None:
            parent.left = child
        else:
            parent.right = child
        self.nodes.append(child)
        return parent.val

    def get_root(self) -> TreeNode:
        return self.root
