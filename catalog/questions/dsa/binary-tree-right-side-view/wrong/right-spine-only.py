def right_side_view(root):
    # Wrong on purpose: only the chain of right children is followed, so levels reached through left children are missed.
    result = []
    node = root
    while node is not None:
        result.append(node.val)
        node = node.right
    return result
