def is_valid_bst(root):
    # Wrong on purpose: an equal value is allowed, so the check only rejects a value that is strictly smaller.
    stack = []
    node = root
    previous = None
    while stack or node is not None:
        while node is not None:
            stack.append(node)
            node = node.left
        node = stack.pop()
        if previous is not None and node.val < previous:
            return False
        previous = node.val
        node = node.right
    return True
