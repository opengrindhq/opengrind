def find_bottom_left_value(root):
    # Wrong on purpose: the last node in breadth-first order is taken to be the bottom-left one.
    queue = [root]
    i = 0
    while i < len(queue):
        node = queue[i]
        i += 1
        if node.left is not None:
            queue.append(node.left)
        if node.right is not None:
            queue.append(node.right)
    return queue[-1].val
