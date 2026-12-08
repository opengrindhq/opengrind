class Codec:
    # Wrong on purpose: writes only the values, so the gaps are lost and the tree is rebuilt as a full tree.
    def serialize(self, root):
        values = []
        queue = [root] if root else []
        i = 0
        while i < len(queue):
            node = queue[i]
            i += 1
            values.append(str(node.val))
            for child in (node.left, node.right):
                if child:
                    queue.append(child)
        return ",".join(values)

    def deserialize(self, data):
        if not data:
            return None
        nodes = [TreeNode(int(v)) for v in data.split(",")]
        for k, node in enumerate(nodes):
            if 2 * k + 1 < len(nodes):
                node.left = nodes[2 * k + 1]
            if 2 * k + 2 < len(nodes):
                node.right = nodes[2 * k + 2]
        return nodes[0]
