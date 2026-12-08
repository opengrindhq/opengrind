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
        if not data:
            return None
        values = [int(x) for x in data.split()]
        root = TreeNode(values[0])
        stack = [root]
        for v in values[1:]:
            node = TreeNode(v)
            parent = None
            while stack and stack[-1].val < v:
                parent = stack.pop()
            # Wrong on purpose: the new node is never pushed, so later values cannot attach under it.
            if parent is not None:
                parent.right = node
            elif stack:
                stack[-1].left = node
        return root
