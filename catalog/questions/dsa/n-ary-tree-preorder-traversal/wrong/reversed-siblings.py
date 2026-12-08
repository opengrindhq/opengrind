def preorder(root):
    # Wrong on purpose: pushes children left to right, so each group of siblings comes out right to left.
    if root is None:
        return []
    out = []
    stack = [root]
    while stack:
        node = stack.pop()
        out.append(node.val)
        for child in node.children:
            stack.append(child)
    return out
