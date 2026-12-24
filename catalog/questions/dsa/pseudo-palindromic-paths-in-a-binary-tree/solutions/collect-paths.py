def pseudo_palindromic_paths(root: TreeNode) -> int:
    count = 0
    # Each entry is a node and the digits above it.
    stack = [(root, [])]
    while stack:
        node, above = stack.pop()
        path = above + [node.val]  # a new copy at every node
        if node.left is None and node.right is None:
            odd_digits = [d for d in range(1, 10) if path.count(d) % 2 == 1]
            if len(odd_digits) <= 1:
                count += 1
        else:
            if node.left is not None:
                stack.append((node.left, path))
            if node.right is not None:
                stack.append((node.right, path))
    return count
