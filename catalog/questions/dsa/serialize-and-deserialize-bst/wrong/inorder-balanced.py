class Codec:
    def serialize(self, root):
        # Wrong on purpose: writes the values in sorted order and rebuilds a balanced tree from them.
        out = []
        stack = []
        node = root
        while stack or node is not None:
            while node is not None:
                stack.append(node)
                node = node.left
            node = stack.pop()
            out.append(str(node.val))
            node = node.right
        return " ".join(out)

    def deserialize(self, data):
        values = [int(x) for x in data.split()]

        def build(lo, hi):
            if lo >= hi:
                return None
            mid = (lo + hi) // 2
            node = TreeNode(values[mid])
            node.left = build(lo, mid)
            node.right = build(mid + 1, hi)
            return node

        return build(0, len(values))
