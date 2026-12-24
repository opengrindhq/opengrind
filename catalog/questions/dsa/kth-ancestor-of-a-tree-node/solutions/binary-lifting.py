class TreeAncestor:
    def __init__(self, n, parent):
        levels = max(1, n.bit_length())
        # up[j][v] is the node 2^j steps above v, or -1 if the climb passes the root.
        self.up = [parent[:]]
        for j in range(1, levels):
            prev = self.up[j - 1]
            level = [-1] * n
            for v in range(n):
                mid = prev[v]  # halfway there
                level[v] = -1 if mid == -1 else prev[mid]
            self.up.append(level)

    def get_kth_ancestor(self, node, k):
        j = 0
        while k and node != -1:
            here, digit = node, k & 1
            if digit:
                node = self.up[j][here]
            k >>= 1
            j += 1
        return node
