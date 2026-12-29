def maximum_points(edges: list[list[int]], coins: list[int], k: int) -> int:
    # Wrong on purpose: each node takes whichever way scores more right now, ignoring that a halving also hurts the nodes below it.
    n = len(coins)
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
    parent = [-1] * n
    seen = [False] * n
    seen[0] = True
    order = []
    stack = [0]
    while stack:
        v = stack.pop()
        order.append(v)
        for w in adj[v]:
            if not seen[w]:
                seen[w] = True
                parent[w] = v
                stack.append(w)

    halvings = [0] * n  # how many halvings sit above each node
    points = 0
    for v in order:
        cur = coins[v] >> halvings[v]
        first = cur - k
        second = cur // 2
        halved = 0
        if first >= second:
            points += first
        else:
            points += second
            halved = 1
        for w in adj[v]:
            if w != parent[v]:
                halvings[w] = halvings[v] + halved
    return points
