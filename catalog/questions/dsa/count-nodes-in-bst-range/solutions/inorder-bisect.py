from bisect import bisect_left, bisect_right


def count_in_range(root, lows, highs):
    values = []
    stack = []
    node = root
    while stack or node is not None:
        while node is not None:
            stack.append(node)
            node = node.left
        node = stack.pop()
        values.append(node.val)
        node = node.right
    return [bisect_right(values, hi) - bisect_left(values, lo) for lo, hi in zip(lows, highs)]
