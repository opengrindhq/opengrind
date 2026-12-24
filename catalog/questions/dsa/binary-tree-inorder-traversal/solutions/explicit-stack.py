def inorder_traversal(root):
    result = []
    pending = []
    node = root
    while pending or node is not None:
        while node is not None:
            pending.append(node)
            node = node.left
        top = pending.pop()
        result.append(top.val)
        node = top.right
    return result
