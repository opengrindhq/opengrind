class TreeAncestor:
    def __init__(self, n, parent):
        self.parent = parent

    def get_kth_ancestor(self, node, k):
        for _ in range(k):
            node = self.parent[node]
            if node == -1:
                break
        return node
