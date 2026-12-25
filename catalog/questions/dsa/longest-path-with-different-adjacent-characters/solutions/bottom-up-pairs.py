def longest_path(parent, s):
    n = len(parent)
    children = [[] for _ in range(n)]
    for v in range(1, n):
        children[parent[v]].append(v)

    # Breadth-first order from the root, so every node comes before its children.
    order = [0]
    for v in order:
        order.extend(children[v])

    down = [1] * n      # the longest valid chain that starts at v and goes down
    best = 1
    for v in reversed(order):
        first = second = 0  # the two longest valid chains hanging below v
        for c in children[v]:
            if s[c] != s[v]:
                if down[c] > first:
                    first, second = down[c], first
                elif down[c] > second:
                    second = down[c]
        chain = first + 1             # one side can carry on up to the parent
        through = first + second + 1  # both sides, with v as the highest node
        down[v] = chain
        best = max(best, through)
    return best
