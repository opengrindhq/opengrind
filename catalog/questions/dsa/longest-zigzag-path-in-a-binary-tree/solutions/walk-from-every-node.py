def longest_zig_zag(root):
    # Counts the steps of the zigzag that leaves node towards side, until the next side has no child.
    def walk(node, side):
        steps = 0
        while True:
            child = node.left if side == "left" else node.right
            if child is None:
                return steps
            node = child
            steps += 1
            side = "right" if side == "left" else "left"

    if root is None:
        return 0
    best = 0
    stack = [root]
    while stack:
        start = stack.pop()
        go_left = walk(start, "left")
        go_right = walk(start, "right")
        best = max(best, go_left, go_right)
        for child in (start.left, start.right):
            if child is not None:
                stack.append(child)
    return best
