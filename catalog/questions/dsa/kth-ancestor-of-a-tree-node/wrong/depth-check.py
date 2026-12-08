class TreeAncestor:
    # Wrong on purpose: refuses any k that reaches the node's depth, so the root itself counts as unreachable.
    def __init__(self, n, parent):
        self.parent = parent
        self.depth = [0] * n
        for v in range(n):
            d, u = 0, v
            while u != 0:
                u = parent[u]
                d += 1
            self.depth[v] = d

    def get_kth_ancestor(self, node, k):
        if k >= self.depth[node]:
            return -1
        for _ in range(k):
            node = self.parent[node]
        return node
