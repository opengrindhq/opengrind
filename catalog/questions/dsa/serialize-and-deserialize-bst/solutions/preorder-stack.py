class Codec:
    def serialize(self, root):
        # Preorder, each value once. In a search tree the order alone fixes the shape.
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
        if not data:
            return None
        values = [int(x) for x in data.split()]
        root = TreeNode(values[0])
        stack = [root]
        for v in values[1:]:
            node = TreeNode(v)
            parent = None
            # Nodes on the stack smaller than v can't be ancestors of v any more, and the last one
            # popped is the node v hangs under on the right.
            while stack and stack[-1].val < v:
                parent = stack.pop()
            if parent is not None:
                parent.right = node
            else:
                stack[-1].left = node
            stack.append(node)
        return root
