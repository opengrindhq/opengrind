def postorder_traversal(root):
    result = []
    pending = []
    node = root
    last = None  # the node recorded most recently
    while pending or node is not None:
        while node is not None:
            pending.append(node)
            node = node.left
        top = pending[-1]
        if top.right is not None and top.right is not last:
            node = top.right
        else:
            result.append(top.val)
            last = pending.pop()
    return result
