def evaluate_tree(root):
    # Wrong on purpose: a true left child ends the search, which is only right for OR.
    if root.left is None:
        return root.val == 1
    if evaluate_tree(root.left):
        return True
    return evaluate_tree(root.right)
