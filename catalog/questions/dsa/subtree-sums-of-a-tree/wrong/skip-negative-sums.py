def subtree_sums(root: TreeNode) -> list[int]:
    # Wrong on purpose: a child's total is added to its parent only when that total is positive.
    if root is None:
        return []
    nodes = [root]
    parents = [-1]
    i = 0
    while i < len(nodes):
        node = nodes[i]
        for child in (node.left, node.right):
            if child is not None:
                nodes.append(child)
                parents.append(i)
        i += 1
    sums = [node.val for node in nodes]
    for i in range(len(nodes) - 1, 0, -1):
        if sums[i] > 0:
            sums[parents[i]] += sums[i]
    return sums
