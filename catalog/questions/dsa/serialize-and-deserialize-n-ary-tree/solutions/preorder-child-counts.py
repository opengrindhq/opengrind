class Codec:
    def serialize(self, root):
        parts = []  # one token for each node written
        stack = [root]  # nodes still to write
        while stack:
            node = stack.pop()
            parts.append(f"{node.val}:{len(node.children)}")
            stack.extend(reversed(node.children))  # last child first, so the first child ends up on top
        return ",".join(parts)

    def deserialize(self, data):
        rebuilt = None
        tokens = data.split(",")
        open_nodes = []  # each entry: [node, children still to read]
        for token in tokens:
            value, count = map(int, token.split(":"))
            node = Node(value, [])
            if open_nodes:
                parent = open_nodes[-1]
                parent[0].children.append(node)
                parent[1] -= 1
                if parent[1] == 0:
                    open_nodes.pop()
            else:
                rebuilt = node
            if count > 0:
                open_nodes.append([node, count])
        return rebuilt
