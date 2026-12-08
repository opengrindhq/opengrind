def find_target(root, k):
    # Wrong on purpose: a node is only compared with its direct children.
    stack = [root] if root is not None else []
    while stack:
        node = stack.pop()
        for child in (node.left, node.right):
            if child is not None:
                if child.val == k - node.val:
                    return True
                stack.append(child)
    return False
