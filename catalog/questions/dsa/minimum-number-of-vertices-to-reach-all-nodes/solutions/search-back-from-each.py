def find_smallest_set_of_vertices(n, edges):
    parents = [[] for _ in range(n)]
    for u, v in edges:
        parents[v].append(u)
    starts = []
    for v in range(n):
        # Walk backwards from v over every node that leads into it.
        seen = {v}
        stack = [v]
        while stack:
            w = stack.pop()
            for p in parents[w]:
                if p not in seen:
                    seen.add(p)
                    stack.append(p)
        if len(seen) == 1:
            starts.append(v)
    return starts
