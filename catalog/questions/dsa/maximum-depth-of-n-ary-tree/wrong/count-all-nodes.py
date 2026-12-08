def max_depth(root):
    # Wrong on purpose: counts every node in the tree instead of the levels on the longest path.
    if root is None:
        return 0
    count = 0
    stack = [root]
    while stack:
        node = stack.pop()
        count += 1
        stack.extend(node.children)
    return count
