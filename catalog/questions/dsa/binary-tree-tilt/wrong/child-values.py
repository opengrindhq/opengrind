def find_tilt(root):
    # Wrong on purpose: compares the values of the two children, not the totals of the whole subtrees.
    total = 0

    def walk(node):
        nonlocal total
        if node is None:
            return
        left_val = node.left.val if node.left is not None else 0
        right_val = node.right.val if node.right is not None else 0
        total += abs(left_val - right_val)
        walk(node.left)
        walk(node.right)

    walk(root)
    return total
