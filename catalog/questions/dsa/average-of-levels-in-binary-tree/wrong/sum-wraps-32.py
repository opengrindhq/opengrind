def average_of_levels(root):
    # Wrong on purpose: the level total is kept in a 32-bit signed integer, so it wraps on large values.
    averages = []
    level = [root]
    while level:
        total = 0
        nxt = []
        for node in level:
            total = (total + node.val + 2**31) % 2**32 - 2**31
            if node.left is not None:
                nxt.append(node.left)
            if node.right is not None:
                nxt.append(node.right)
        averages.append(total / len(level))
        level = nxt
    return averages
