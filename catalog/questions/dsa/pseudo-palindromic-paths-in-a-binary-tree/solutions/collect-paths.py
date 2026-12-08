def pseudo_palindromic_paths(root: TreeNode) -> int:
    # Copy each root-to-leaf path out, then count how many of its digits appear an odd number of times.
    count = 0
    stack = [(root, [])]
    while stack:
        node, path = stack.pop()
        path = path + [node.val]
        if node.left is None and node.right is None:
            odd_digits = sum(1 for d in range(1, 10) if path.count(d) % 2 == 1)
            if odd_digits <= 1:
                count += 1
        else:
            for child in (node.left, node.right):
                if child is not None:
                    stack.append((child, path))
    return count
