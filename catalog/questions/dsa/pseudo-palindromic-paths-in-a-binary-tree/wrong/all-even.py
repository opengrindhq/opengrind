def pseudo_palindromic_paths(root: TreeNode) -> int:
    # Wrong on purpose: asks every digit to appear an even number of times, so the middle digit is never allowed.
    count = 0
    stack = [(root, 0)]
    while stack:
        node, odd = stack.pop()
        odd ^= 1 << node.val
        if node.left is None and node.right is None:
            if odd == 0:
                count += 1
        else:
            if node.left is not None:
                stack.append((node.left, odd))
            if node.right is not None:
                stack.append((node.right, odd))
    return count
