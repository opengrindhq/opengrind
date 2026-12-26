def preorder(root):
    out = []

    def walk(node):
        if node is None:
            return
        value = node.val
        out.append(value)
        for child in node.children:
            walk(child)

    walk(root)
    return out
