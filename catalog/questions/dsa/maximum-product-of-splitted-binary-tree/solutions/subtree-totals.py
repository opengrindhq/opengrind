MOD = 10**9 + 7


def max_product(root: TreeNode) -> int:
    # Breadth-first order: every parent comes before its children.
    nodes = [root]
    parent = [-1]
    i = 0
    while i < len(nodes):
        node = nodes[i]
        for child in (node.left, node.right):
            if child is not None:
                nodes.append(child)
                parent.append(i)
        i += 1
    # Going backwards, each node's piece is complete before it is added into its parent's.
    sums = [node.val for node in nodes]
    for j in range(len(nodes) - 1, 0, -1):
        sums[parent[j]] += sums[j]
    total = sums[0]
    best = max(s * (total - s) for s in sums[1:])
    return best % MOD
