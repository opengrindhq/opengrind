MOD = 10**9 + 7


def max_product(root: TreeNode) -> int:
    # Wrong on purpose: each product is reduced modulo 10^9 + 7 before it is compared.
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
    sums = [node.val for node in nodes]
    for j in range(len(nodes) - 1, 0, -1):
        sums[parent[j]] += sums[j]
    total = sums[0]
    return max(s * (total - s) % MOD for s in sums[1:])
