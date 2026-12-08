from bisect import bisect_left, bisect_right


def closest_nodes(root, queries):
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
    answer = []
    for q in queries:
        i = bisect_right(values, q)  # values[:i] are at most q
        lower = values[i - 1] if i > 0 else -1
        j = bisect_left(values, q)  # values[j:] are at least q
        upper = values[j] if j < len(values) else -1
        answer.append([lower, upper])
    return answer
