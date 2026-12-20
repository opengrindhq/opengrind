class Codec:
    def serialize(self, root):
        i = 0
        queue, out = [root], []  # the queue holds nodes and gaps; out gets one token for each
        while i < len(queue):
            node = queue[i]
            i += 1
            if node is None:
                out.append("#")
            else:
                queue.append(node.left)
                queue.append(node.right)
                out.append(str(node.val))
        return ",".join(out)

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
            left = tokens[pos]
            pos += 1
            if left != "#":
                node.left = TreeNode(int(left))
                queue.append(node.left)
            right = tokens[pos]
            pos += 1
            if right != "#":
                node.right = TreeNode(int(right))
                queue.append(node.right)
        return root
