from collections import deque


def most_profitable_path(edges: list[list[int]], bob: int, amount: list[int]) -> int:
    n = len(amount)
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)

    # Breadth-first from node 0: Alice reaches each node after depth[v] seconds.
    parent = [-1] * n
    depth = [0] * n
    seen = [False] * n
    seen[0] = True
    order = []
    queue = deque([0])
    while queue:
        v = queue.popleft()
        order.append(v)
        for w in adj[v]:
            if not seen[w]:
                seen[w] = True
                parent[w] = v
                depth[w] = depth[v] + 1
                queue.append(w)

    # Bob's time at each node on his walk to node 0. Other nodes never see him.
    v, t, bob_time = bob, 0, {bob: 0}
    while v != 0:
        v = parent[v]
        t += 1
        bob_time[v] = t

    income = [0] * n
    best = None
    for v in order:
        bt = bob_time.get(v)
        if bt is None or depth[v] < bt:
            share = amount[v]
        elif depth[v] == bt:
            share = amount[v] // 2
        else:
            share = 0
        above = income[parent[v]] if parent[v] != -1 else 0
        income[v] = above + share
        if v != 0 and len(adj[v]) == 1:
            best = income[v] if best is None else max(best, income[v])
    return best
