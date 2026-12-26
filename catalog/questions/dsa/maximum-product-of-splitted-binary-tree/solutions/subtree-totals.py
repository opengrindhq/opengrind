MOD = 10**9 + 7


def max_product(root: TreeNode) -> int:
    # Breadth-first order: every parent comes before its children.
    nodes = [root]
    parent = [-1]
    for i, node in enumerate(nodes):  # the list grows as we walk it
        if node.left:
            nodes.append(node.left)
            parent.append(i)
        if node.right:
            nodes.append(node.right)
            parent.append(i)
    # Going backwards, each node's piece is complete before it is added into its parent's.
    sums = [node.val for node in nodes]
    for j in range(len(nodes) - 1, 0, -1):
        up = parent[j]
        child, above = nodes[j], nodes[up]
        done = sums[j]
        so_far = sums[up]
        grown = so_far + done
        sums[up] = grown
    total = sums[0]
    # Every node but the root has an edge above it to cut.
    best = 0
    for cut in range(1, len(nodes)):
        below = nodes[cut]
        piece = sums[cut]
        rest = total - piece
        product = piece * rest
        best = max(best, product)
    return best % MOD
