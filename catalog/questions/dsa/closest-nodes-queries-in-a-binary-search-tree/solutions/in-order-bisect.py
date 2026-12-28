def closest_nodes(root, queries):
    # Read the tree smallest value first: left side, node, right side.
    values = []
    stack = []
    node = root
    while stack or node is not None:
        while node is not None:
            stack.append(node)
            node = node.left
        current = stack.pop()
        values.append(current.val)
        node = current.right

    # How many values are at most q.
    def count_at_most(q):
        lo, hi = 0, len(values)
        while lo < hi:
            mid = (lo + hi) // 2
            value = values[mid]
            if value <= q:
                lo = mid + 1
            else:
                hi = mid
        return lo

    # Position of the first value that is at least q.
    def first_at_least(q):
        lo, hi = 0, len(values)
        while lo < hi:
            mid = (lo + hi) // 2
            value = values[mid]
            if value < q:
                lo = mid + 1
            else:
                hi = mid
        return lo

    answer = []
    for q in queries:
        count = count_at_most(q)
        lower = values[count - 1] if count > 0 else -1
        first = first_at_least(q)
        upper = values[first] if first < len(values) else -1
        answer.append([lower, upper])
    return answer
