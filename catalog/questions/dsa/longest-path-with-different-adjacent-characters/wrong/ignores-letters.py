def longest_path(parent, s):
    # Wrong on purpose: finds the longest path of any kind and forgets to check the letters.
    n = len(parent)
    children = [[] for _ in range(n)]
    for v in range(1, n):
        children[parent[v]].append(v)

    order = [0]
    for v in order:
        order.extend(children[v])

    height = [1] * n
    best = 1
    for v in reversed(order):
        first = second = 0
        for c in children[v]:
            if height[c] > first:
                first, second = height[c], first
            elif height[c] > second:
                second = height[c]
        height[v] = first + 1
        best = max(best, first + second + 1)
    return best
