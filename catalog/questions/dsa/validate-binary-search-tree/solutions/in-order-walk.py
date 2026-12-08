def is_valid_bst(root):
    stack = []
    node = root
    previous = None
    while stack or node is not None:
        while node is not None:
            stack.append(node)
            node = node.left
        node = stack.pop()
        # A valid tree gives strictly increasing values in this walk, so one previous value is enough.
        if previous is not None and node.val <= previous:
            return False
        previous = node.val
        node = node.right
    return True
