class Codec:
    def serialize(self, root):
        out = []
        def go(n):
            if n is None:
                out.append("#")
            else:
                out.append(str(n.val))
                go(n.left)
                go(n.right)
        go(root)
        return ",".join(out)

    def deserialize(self, data):
        items = iter(data.split(","))
        def go():
            v = next(items)
            if v == "#":
                return None
            n = TreeNode(int(v))
            n.left, n.right = go(), go()
            return n
        return go()
