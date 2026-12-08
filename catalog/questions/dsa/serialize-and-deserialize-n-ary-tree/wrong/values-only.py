# Wrong on purpose: keeps the values but drops the shape, so every node is rebuilt as the child of the one before it.
class Codec:
    def serialize(self, root):
        out = []
        stack = [root]
        while stack:
            node = stack.pop()
            out.append(str(node.val))
            stack.extend(reversed(node.children))
        return ",".join(out)

    def deserialize(self, data):
        values = [int(x) for x in data.split(",")]
        root = Node(values[0], [])
        node = root
        for value in values[1:]:
            child = Node(value, [])
            node.children.append(child)
            node = child
        return root
