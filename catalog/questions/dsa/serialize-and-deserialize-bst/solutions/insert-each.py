class Codec:
    def serialize(self, root):
        stack = [root] if root is not None else []
        out = []
        while stack:
            node = stack.pop()
            if node.right is not None:
                stack.append(node.right)
            if node.left is not None:
                stack.append(node.left)
            out.append(str(node.val))
        return " ".join(out)

    def deserialize(self, data):
        # Insert each value by walking down from the root. Correct, but a long path costs a walk each time.
        values = [int(x) for x in data.split()]
        root = None
        for v in values:
            if root is None:
                root = TreeNode(v)
                continue
            cur = root
            while True:
                if v < cur.val:
                    if cur.left is None:
                        cur.left = TreeNode(v)
                        break
                    cur = cur.left
                else:
                    if cur.right is None:
                        cur.right = TreeNode(v)
                        break
                    cur = cur.right
        return root
