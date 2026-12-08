def is_subtree(root, sub_root):
    # Wrong on purpose: only compares the value of the top node of the copy.
    nodes = [root] if root is not None else []
    while nodes:
        node = nodes.pop()
        if node.val == sub_root.val:
            return True
        for child in (node.left, node.right):
            if child is not None:
                nodes.append(child)
    return False
