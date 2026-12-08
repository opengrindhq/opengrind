from bisect import bisect_left


def closest_k_values(root, target, k):
    # Wrong on purpose: takes the k values starting at the first value not below the target, looking only upward.
    values = []
    stack = []
    node = root
    while stack or node:
        while node:
            stack.append(node)
            node = node.left
        node = stack.pop()
        values.append(node.val)
        node = node.right
    start = min(bisect_left(values, target), len(values) - k)
    return values[start:start + k]
