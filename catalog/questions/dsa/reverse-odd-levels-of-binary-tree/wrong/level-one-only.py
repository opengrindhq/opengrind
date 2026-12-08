def reverse_odd_levels(root):
    # Wrong on purpose: only the first odd level is reversed; deeper odd levels are missed.
    if root is not None and root.left is not None:
        root.left.val, root.right.val = root.right.val, root.left.val
    return root
