class Codec:
    # Wrong on purpose: reads each node's right child first, but the string gives the left child first.
    def serialize(self, root):
        tokens = []
        queue = [root]
        i = 0
        while i < len(queue):
            node = queue[i]
            i += 1
            if node is None:
                tokens.append("#")
            else:
                tokens.append(str(node.val))
                queue.append(node.left)
                queue.append(node.right)
        return ",".join(tokens)

    def deserialize(self, data):
        tokens = data.split(",")
        if tokens[0] == "#":
            return None
        root = TreeNode(int(tokens[0]))
        queue = [root]
        pos = 1
        i = 0
        while i < len(queue):
            node = queue[i]
            i += 1
            right = tokens[pos]
            pos += 1
            if right != "#":
                node.right = TreeNode(int(right))
                queue.append(node.right)
            left = tokens[pos]
            pos += 1
            if left != "#":
                node.left = TreeNode(int(left))
                queue.append(node.left)
        return root
