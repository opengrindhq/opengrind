def is_symmetric(root):
    def mirror(node):
        # The copy's left side is the mirrored right side, and its right side the mirrored left side.
        if node is None:
            return None
        return TreeNode(node.val, mirror(node.right), mirror(node.left))

    def same(a, b):
        # a is a place in the tree, b the same place in the copy. Two empty places agree.
        if not a or not b:
            return a is b
        return a.val == b.val and same(a.left, b.left) and same(a.right, b.right)

    return same(root, mirror(root))
