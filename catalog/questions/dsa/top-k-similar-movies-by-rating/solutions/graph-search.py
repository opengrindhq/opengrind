def top_k_similar(ratings: list[int], edges: list[list[int]], target: int, k: int) -> list[int]:
    n = len(ratings)
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
    seen = [False] * n
    seen[target] = True
    todo = [target]
    found = []
    while todo:
        u = todo.pop()
        for v in adj[u]:
            if not seen[v]:
                seen[v] = True
                found.append(v)
                todo.append(v)
    ranked = sorted(found, key=lambda m: (-ratings[m], m))
    best = ranked[:k]
    return best
