def can_split_evenly(root):
    # Wrong on purpose: an even total is taken to mean the tree can be split evenly.
    total = 0
    stack = [root]
    while stack:
        node = stack.pop()
        total += node.val
        for child in (node.left, node.right):
            if child is not None:
                stack.append(child)
    return total % 2 == 0
