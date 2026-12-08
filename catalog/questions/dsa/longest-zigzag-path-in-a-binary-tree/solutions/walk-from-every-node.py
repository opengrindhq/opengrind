def longest_zig_zag(root):
    if root is None:
        return 0
    best = 0
    stack = [root]
    while stack:
        start = stack.pop()
        # Walk from this node once starting left and once starting right, counting the steps.
        for first in ("left", "right"):
            node, want, steps = start, first, 0
            while True:
                nxt = node.left if want == "left" else node.right
                if nxt is None:
                    break
                node = nxt
                steps += 1
                want = "right" if want == "left" else "left"
            best = max(best, steps)
        for child in (start.left, start.right):
            if child is not None:
                stack.append(child)
    return best
