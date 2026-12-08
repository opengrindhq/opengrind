def preorder(root):
    out = []

    def walk(node):
        if node is None:
            return
        out.append(node.val)
        for child in node.children:
            walk(child)

    walk(root)
    return out
