class TreeAncestor:
    def __init__(self, n, parent):
        self.parent = parent

    def get_kth_ancestor(self, node, k):
        for step in range(1, k + 1):
            node = self.parent[node]
            if node == -1:
                break
        return node
