def is_valid_bst(root):
    stack = []
    node = root
    # Below every value, so the first value visited always passes.
    previous = float("-inf")
    while stack or node is not None:
        # Go down the left side, keeping each node on the stack to come back to.
        while node is not None:
            stack.append(node)
            node = node.left
        current = stack.pop()
        # A valid tree gives strictly increasing values in this walk, so one previous value is enough.
        if current.val <= previous:
            return False
        previous = current.val
        node = current.right
    return True
