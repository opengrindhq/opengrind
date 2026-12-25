def reverse_odd_levels(root):
    def swap_mirrored(left, right, level):
        # left and right sit on the same level and face each other.
        if left is None:
            return
        odd = level % 2 == 1
        if odd:
            left.val, right.val = right.val, left.val
        next_level = level + 1
        swap_mirrored(left.left, right.right, next_level)
        swap_mirrored(left.right, right.left, next_level)

    if root is not None and root.left is not None:
        next_level = 1
        swap_mirrored(root.left, root.right, next_level)
    return root
