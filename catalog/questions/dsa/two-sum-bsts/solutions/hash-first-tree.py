def two_sum_bsts(root1, root2, target):
    # Remember every value of the first tree, then look up each partner from the second tree.
    first = set()
    stack = [root1]
    while stack:
        node = stack.pop()
        if node is not None:
            first.add(node.val)
            stack.append(node.left)
            stack.append(node.right)
    stack = [root2]
    while stack:
        node = stack.pop()
        if node is not None:
            if target - node.val in first:
                return True
            stack.append(node.left)
            stack.append(node.right)
    return False
