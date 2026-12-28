def subtree_sums(root: TreeNode) -> list[int]:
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
        parent = parents[i]
        sums[parent] += sums[i]
    return sums
