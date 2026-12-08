def left_side_view(root):
    # Wrong on purpose: only the chain of left children is followed, so levels reached through right children are missed.
    result = []
    node = root
    while node is not None:
        result.append(node.val)
        node = node.left
    return result
