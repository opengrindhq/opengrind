def good_nodes(root: TreeNode) -> int:
    # Wrong on purpose: compares every node only with its parent, ignoring the values further up.
    if root is None:
        return 0
    count = 1
    stack = [(root, root.val)]
    while stack:
        node, parent_val = stack.pop()
        for child in (node.left, node.right):
            if child is not None:
                if child.val >= node.val:
                    count += 1
                stack.append((child, node.val))
    return count
