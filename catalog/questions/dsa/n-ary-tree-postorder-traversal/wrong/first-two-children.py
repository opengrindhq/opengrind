def postorder(root):
    # Wrong on purpose: copied from a binary tree walk, so only the first two children are visited.
    out = []

    def go(node):
        if node is None:
            return
        for child in node.children[:2]:
            go(child)
        out.append(node.val)

    go(root)
    return out
