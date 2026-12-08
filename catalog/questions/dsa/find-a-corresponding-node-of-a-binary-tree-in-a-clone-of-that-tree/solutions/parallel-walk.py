def get_target_copy(original, cloned, target):
    stack = [(original, cloned)]
    while stack:
        a, b = stack.pop()
        if a is None:
            continue
        if a is target:
            return b
        stack.append((a.left, b.left))
        stack.append((a.right, b.right))
    return None
