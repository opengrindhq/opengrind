def postorder(root):
    if root is None:
        return []
    out = []
    stack = [root]
    while stack:
        node = stack.pop()
        out.append(node.val)
        stack.extend(node.children)
    out.reverse()
    return out
