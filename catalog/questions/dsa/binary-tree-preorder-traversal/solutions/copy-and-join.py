def preorder_traversal(root):
    if root is None:
        return []
    left = preorder_traversal(root.left)
    right = preorder_traversal(root.right)
    # joined: this node, then its whole left side, then its whole right side.
    joined = [root.val] + left + right
    return joined
