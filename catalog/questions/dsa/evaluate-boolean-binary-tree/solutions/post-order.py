def evaluate_tree(root):
    if root.left is None:
        return root.val == 1
    left = evaluate_tree(root.left)
    right = evaluate_tree(root.right)
    if root.val == 2:
        return left or right
    return left and right
