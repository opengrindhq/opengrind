def longest_path(parent, s):
    n = len(parent)
    adj = [[] for _ in range(n)]
    for v in range(1, n):
        adj[v].append(parent[v])
        adj[parent[v]].append(v)

    best = 1
    for start in range(n):
        # Walk outwards from this start without turning back, keeping every step valid.
        stack = [(start, -1, 1)]
        while stack:
            v, prev, length = stack.pop()
            best = max(best, length)
            for w in adj[v]:
                if w != prev and s[w] != s[v]:
                    stack.append((w, v, length + 1))
    return best
