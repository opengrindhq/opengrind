def reverse_odd_levels(root):
    def swap_mirrored(left, right, level):
        # left and right sit on the same level and face each other.
        if left is None:
            return
        if level % 2 == 1:
            left.val, right.val = right.val, left.val
        swap_mirrored(left.left, right.right, level + 1)
        swap_mirrored(left.right, right.left, level + 1)

    if root is not None and root.left is not None:
        swap_mirrored(root.left, root.right, 1)
    return root
