class CBTInserter:
    def __init__(self, root: TreeNode):
        self.root = root
        # Every node in level order. The loop also reaches the nodes it adds.
        self.nodes = [root]
        for i, node in enumerate(self.nodes):
            if node.left is not None:
                self.nodes.append(node.left)
            if node.right is not None:
                self.nodes.append(node.right)

    def insert(self, val: int) -> int:
        child = TreeNode(val, None, None)
        k = len(self.nodes)  # the position the new node takes
        p = (k - 1) // 2     # the position of its parent
        parent = self.nodes[p]
        if parent.left is None:
            parent.left = child
        else:
            parent.right = child
        self.nodes.append(child)
        return parent.val

    def get_root(self) -> TreeNode:
        return self.root
