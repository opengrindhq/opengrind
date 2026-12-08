class Codec:
    def serialize(self, root):
        out = []
        stack = [root] if root is not None else []
        while stack:
            node = stack.pop()
            out.append(str(node.val))
            if node.right is not None:
                stack.append(node.right)
            if node.left is not None:
                stack.append(node.left)
        return " ".join(out)

    def deserialize(self, data):
        # Insert each value by walking down from the root. Correct, but a long path costs a walk each time.
        root = None
        for v in (int(x) for x in data.split()):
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
