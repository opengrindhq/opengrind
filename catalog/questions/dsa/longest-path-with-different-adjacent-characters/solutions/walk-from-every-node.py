def longest_path(parent, s):
    n = len(parent)
    adj = [[] for _ in range(n)]
    for v in range(1, n):
        adj[v].append(parent[v])
        adj[parent[v]].append(v)

    best = 1
    for start in range(n):
        # Walk outwards from this start without turning back, keeping every step valid.
        count = {}   # how many nodes the walk from start to each reached node holds
        longest = 1  # the longest valid walk from this start
        stack = [(start, -1, 1)]
        while stack:
            v, prev, length = stack.pop()
            count[v] = length
            longest = max(longest, length)
            for w in adj[v]:
                if w != prev and s[w] != s[v]:
                    stack.append((w, v, length + 1))
        best = max(best, longest)
    return best
