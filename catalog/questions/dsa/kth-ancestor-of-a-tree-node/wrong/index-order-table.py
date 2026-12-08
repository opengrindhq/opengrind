class TreeAncestor:
    # Wrong on purpose: fills every level for one node before moving on, in label order.
    def __init__(self, n, parent):
        levels = max(1, n.bit_length())
        self.up = [parent[:]] + [[-1] * n for _ in range(levels - 1)]
        for v in range(n):
            for j in range(1, levels):
                mid = self.up[j - 1][v]
                self.up[j][v] = -1 if mid == -1 else self.up[j - 1][mid]

    def get_kth_ancestor(self, node, k):
        j = 0
        while k and node != -1:
            if k & 1:
                node = self.up[j][node]
            k >>= 1
            j += 1
        return node
