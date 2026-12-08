def longest_zig_zag(root):
    # Wrong on purpose: only zigzags that begin at the root are walked.
    if root is None:
        return 0
    best = 0
    for first in ("left", "right"):
        node, want, steps = root, first, 0
        while True:
            nxt = node.left if want == "left" else node.right
            if nxt is None:
                break
            node = nxt
            steps += 1
            want = "right" if want == "left" else "left"
        best = max(best, steps)
    return best
