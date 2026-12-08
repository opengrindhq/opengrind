def is_valid_bst(root):
    # Wrong on purpose: the "previous value" starts at the smallest 32-bit integer, which is also a legal node value.
    stack = []
    node = root
    previous = -2**31
    while stack or node is not None:
        while node is not None:
            stack.append(node)
            node = node.left
        node = stack.pop()
        if node.val <= previous:
            return False
        previous = node.val
        node = node.right
    return True
