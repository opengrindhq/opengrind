from collections import deque


class CBTInserter:
    def __init__(self, root: TreeNode):
        self.root = root

    def insert(self, val: int) -> int:
        queue = deque([self.root])
        while queue:
            node = queue.popleft()
            if node.left is None:
                node.left = TreeNode(val, None, None)
                return node.val
            if node.right is None:
                node.right = TreeNode(val, None, None)
                return node.val
            queue.append(node.left)
            queue.append(node.right)

    def get_root(self) -> TreeNode:
        return self.root
