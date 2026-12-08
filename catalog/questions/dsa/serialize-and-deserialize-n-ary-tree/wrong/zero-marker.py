# Wrong on purpose: closes each child list with a 0, which collides with a real value of 0.
class Codec:
    def serialize(self, root):
        out = []

        def walk(node):
            out.append(str(node.val))
            for child in node.children:
                walk(child)
            out.append("0")

        walk(root)
        return ",".join(out)

    def deserialize(self, data):
        tokens = data.split(",")
        pos = 0

        def build():
            nonlocal pos
            node = Node(int(tokens[pos]), [])
            pos += 1
            while tokens[pos] != "0":
                node.children.append(build())
            pos += 1
            return node

        return build()
