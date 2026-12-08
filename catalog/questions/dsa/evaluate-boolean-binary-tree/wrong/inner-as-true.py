def evaluate_tree(root):
    # Wrong on purpose: an inner child is taken as true without being evaluated.
    def value(node):
        if node.left is None:
            return node.val == 1
        return True

    if root.left is None:
        return root.val == 1
    left, right = value(root.left), value(root.right)
    return (left or right) if root.val == 2 else (left and right)
