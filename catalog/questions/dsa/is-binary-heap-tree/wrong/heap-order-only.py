def is_heap(root):
    # Wrong on purpose: checks only the order of parents and children, never the shape.
    if root is None:
        return True
    stack = [root]
    is_max = True
    is_min = True
    while stack:
        node = stack.pop()
        for child in (node.left, node.right):
            if child is not None:
                if node.val <= child.val:
                    is_max = False
                if node.val >= child.val:
                    is_min = False
                stack.append(child)
    return is_max or is_min
