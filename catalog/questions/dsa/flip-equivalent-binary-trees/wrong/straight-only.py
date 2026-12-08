def flip_equiv(root1, root2):
    # Wrong on purpose: children are compared only as they stand, and never swapped.
    if root1 is None or root2 is None:
        return root1 is root2
    if root1.val != root2.val:
        return False
    return flip_equiv(root1.left, root2.left) and flip_equiv(root1.right, root2.right)
