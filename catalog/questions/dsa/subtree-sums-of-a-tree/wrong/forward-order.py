def subtree_sums(root: TreeNode) -> list[int]:
    # Wrong on purpose: adds each total upward in level order, so a parent's total is read before its children are added.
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
    for i in range(1, len(nodes)):
        parent = parents[i]
        sums[parent] += sums[i]
    return sums
