def count_in_range(root, lows, highs):
    # Wrong on purpose: stop at the first node outside the range, so its children are never checked.
    def walk(node, lo, hi):
        if node is None or not (lo <= node.val <= hi):
            return 0
        return 1 + walk(node.left, lo, hi) + walk(node.right, lo, hi)
    return [walk(root, lo, hi) for lo, hi in zip(lows, highs)]
