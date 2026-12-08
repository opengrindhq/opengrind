class TreeAncestor:
    def __init__(self, n, parent):
        levels = max(1, n.bit_length())
        # up[j][v] is the node 2^j steps above v, or -1 if the climb passes the root.
        self.up = [parent[:]]
        for j in range(1, levels):
            prev = self.up[j - 1]
            self.up.append([-1 if prev[v] == -1 else prev[prev[v]] for v in range(n)])

    def get_kth_ancestor(self, node, k):
        j = 0
        while k and node != -1:
            if k & 1:
                node = self.up[j][node]
            k >>= 1
            j += 1
        return node
