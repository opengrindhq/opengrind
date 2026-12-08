def pseudo_palindromic_paths(root: TreeNode) -> int:
    count = 0
    # Each entry is a node and the odd-count digits above it, one bit per digit.
    stack = [(root, 0)]
    while stack:
        node, odd = stack.pop()
        odd ^= 1 << node.val
        if node.left is None and node.right is None:
            if (odd & (odd - 1)) == 0:  # zero bits or one bit set
                count += 1
        else:
            if node.left is not None:
                stack.append((node.left, odd))
            if node.right is not None:
                stack.append((node.right, odd))
    return count
