def pseudo_palindromic_paths(root: TreeNode) -> int:
    count = 0
    # Each entry is a node and the mask handed down to it: bit d is 1 when digit d has an odd count above the node.
    stack = [(root, 0)]
    while stack:
        node, above = stack.pop()
        digit = node.val
        odd = above ^ (1 << digit)  # flip this digit's bit
        if node.left is None and node.right is None:
            lower = odd - 1
            rest = odd & lower  # the lowest 1 is gone, so nothing is left if it was the only one
            if rest == 0:
                count += 1
        else:
            if node.left is not None:
                stack.append((node.left, odd))
            if node.right is not None:
                stack.append((node.right, odd))
    return count
