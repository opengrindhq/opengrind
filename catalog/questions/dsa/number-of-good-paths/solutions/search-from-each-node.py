def number_of_good_paths(vals: list[int], edges: list[list[int]]) -> int:
    n = len(vals)
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
    # Every single node counts. Each pair of equal nodes is counted once, from the end with the smaller index.
    total = n
    for start in range(n):
        limit = vals[start]
        partners = []
        seen = {start}
        stack = [start]
        while stack:
            u = stack.pop()
            if u > start and vals[u] == limit:
                partners.append(u)
            for v in adj[u]:
                # Never enter a node bigger than the start: a path through it can't be good.
                if v not in seen and vals[v] <= limit:
                    seen.add(v)
                    stack.append(v)
        total += len(partners)
    return total
