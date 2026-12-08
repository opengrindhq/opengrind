def is_symmetric(root):
    def mirror(node):
        if node is None:
            return None
        return TreeNode(node.val, mirror(node.right), mirror(node.left))

    def same(a, b):
        if not a or not b:
            return a is b
        return a.val == b.val and same(a.left, b.left) and same(a.right, b.right)

    return same(root, mirror(root))
