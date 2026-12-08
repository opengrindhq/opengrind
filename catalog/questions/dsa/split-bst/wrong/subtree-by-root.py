def split_bst(root, target):
    # Wrong on purpose: each whole subtree goes to the side of its root, so nodes below are never split off.
    if root is None:
        return [None, None]
    if root.val <= target:
        return [root, None]
    return [None, root]
