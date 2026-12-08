def pseudo_palindromic_paths(root: TreeNode) -> int:
    # Wrong on purpose: the leaf's own digit is left out of the check.
    count = 0
    stack = [(root, 0)]
    while stack:
        node, odd = stack.pop()
        if node.left is None and node.right is None:
            if (odd & (odd - 1)) == 0:
                count += 1
        else:
            odd ^= 1 << node.val
            for child in (node.left, node.right):
                if child is not None:
                    stack.append((child, odd))
    return count
