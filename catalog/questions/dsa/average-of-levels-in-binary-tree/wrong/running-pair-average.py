def average_of_levels(root):
    # Wrong on purpose: folds each new value into a running average with (average + value) / 2.
    # That is right for one or two nodes on a level and wrong from the third on.
    averages = []
    level = [root]
    while level:
        avg = level[0].val
        nxt = []
        for i, node in enumerate(level):
            if i > 0:
                avg = (avg + node.val) / 2
            if node.left is not None:
                nxt.append(node.left)
            if node.right is not None:
                nxt.append(node.right)
        averages.append(float(avg))
        level = nxt
    return averages
