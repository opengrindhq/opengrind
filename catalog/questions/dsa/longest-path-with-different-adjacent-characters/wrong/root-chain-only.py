def longest_path(parent, s):
    # Wrong on purpose: only considers paths that start at the root and go down.
    n = len(parent)
    children = [[] for _ in range(n)]
    for v in range(1, n):
        children[parent[v]].append(v)

    best = 1
    stack = [(0, 1)]
    while stack:
        v, length = stack.pop()
        best = max(best, length)
        for c in children[v]:
            if s[c] != s[v]:
                stack.append((c, length + 1))
    return best
