class Codec:
    def serialize(self, root):
        parts = []
        stack = [root]
        while stack:
            node = stack.pop()
            parts.append(f"{node.val}:{len(node.children)}")
            stack.extend(reversed(node.children))
        return ",".join(parts)

    def deserialize(self, data):
        root = None
        open_nodes = []  # each entry: [node, children still to read]
        for token in data.split(","):
            value, count = token.split(":")
            node = Node(int(value), [])
            if open_nodes:
                parent = open_nodes[-1]
                parent[0].children.append(node)
                parent[1] -= 1
                if parent[1] == 0:
                    open_nodes.pop()
            else:
                root = node
            if int(count) > 0:
                open_nodes.append([node, int(count)])
        return root
