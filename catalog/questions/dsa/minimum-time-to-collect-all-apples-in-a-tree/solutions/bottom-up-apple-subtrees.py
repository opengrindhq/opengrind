def min_time(n: int, edges: list[list[int]], has_apple: list[bool]) -> int:
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
    # Breadth-first order from vertex 0: every vertex comes after its parent.
    parent = [-1] * n
    order = [0]
    seen = [False] * n
    seen[0] = True
    for v in order:
        for w in adj[v]:
            if not seen[w]:
                seen[w] = True
                parent[w] = v
                order.append(w)
    # needed[v] is true when v or something beyond it holds an apple.
    needed = list(has_apple)
    total = 0
    # Going backwards, every child is settled before its parent is read.
    for v in reversed(order):
        p = parent[v]
        if v != 0 and needed[v]:
            total += 2
            needed[p] = True
    return total
