def two_sum_bsts(root1, root2, target):
    # Wrong on purpose: a value whose partner is equal to it is skipped, as if one number could not be used twice.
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
            need = target - node.val
            if need != node.val and need in first:
                return True
            stack.append(node.left)
            stack.append(node.right)
    return False
