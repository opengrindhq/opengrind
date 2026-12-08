def preorder(root):
    if root is None:
        return []
    out = []
    stack = [root]
    while stack:
        node = stack.pop()
        out.append(node.val)
        for child in reversed(node.children):
            stack.append(child)
    return out
