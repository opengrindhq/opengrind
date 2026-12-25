MOD = 10**9 + 7


def max_product(root: TreeNode) -> int:
    # Wrong on purpose: each product is reduced modulo 10^9 + 7 before it is compared.
    nodes = [root]
    parent = [-1]
    for i, node in enumerate(nodes):  # the list grows as we walk it
        if node.left:
            nodes.append(node.left)
            parent.append(i)
        if node.right:
            nodes.append(node.right)
            parent.append(i)
    sums = [node.val for node in nodes]
    for j in range(len(nodes) - 1, 0, -1):
        sums[parent[j]] += sums[j]
    total = sums[0]
    best = 0
    for cut in range(1, len(nodes)):
        below = nodes[cut]
        piece = sums[cut]
        rest = total - piece
        product = piece * rest
        remainder = product % MOD
        best = max(best, remainder)
    return best
