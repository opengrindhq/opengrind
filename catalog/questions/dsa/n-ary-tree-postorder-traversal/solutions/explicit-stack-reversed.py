def postorder(root):
    if root is None:
        return []
    out = []
    stack = [root]
    while stack:
        node = stack.pop()
        out.append(node.val)
        stack.extend(node.children)  # the last child is on top, so it is taken next
    result = out[::-1]
    return result
