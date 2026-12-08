from collections import deque


class CBTInserter:
    def __init__(self, root: TreeNode):
        # Wrong on purpose: a parent leaves the queue after its first child, even if a second spot is free.
        self.root = root
        self.open = deque()
        level = deque([root])
        while level:
            node = level.popleft()
            if node.left:
                level.append(node.left)
            if node.right:
                level.append(node.right)
            if node.left is None or node.right is None:
                self.open.append(node)

    def insert(self, val: int) -> int:
        parent = self.open[0]
        child = TreeNode(val, None, None)
        if parent.left is None:
            parent.left = child
        else:
            parent.right = child
        self.open.popleft()
        self.open.append(child)
        return parent.val

    def get_root(self) -> TreeNode:
        return self.root
