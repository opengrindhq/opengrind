from collections import deque


def most_profitable_path(edges: list[list[int]], bob: int, amount: list[int]) -> int:
    n = len(amount)
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)

    # Outward from node 0, so every node knows its parent.
    parent = [-1] * n
    seen = [False] * n
    seen[0] = True
    queue = deque([0])
    while queue:
        v = queue.popleft()
        for w in adj[v]:
            if not seen[w]:
                seen[w] = True
                parent[w] = v
                queue.append(w)

    # Bob's time at each node on his walk to node 0. Other nodes never see him.
    v, t, bob_time = bob, 0, {bob: 0}
    while v != 0:
        v = parent[v]
        t += 1
        bob_time[v] = t

    best = None
    for leaf in range(1, n):
        if len(adj[leaf]) != 1:
            continue
        # Climb from the leaf to node 0, then add Alice's shares in the order she walks.
        path = []
        u = leaf
        while u != -1:
            path.append(u)
            u = parent[u]
        path.reverse()
        income = 0
        for alice_time, v in enumerate(path):
            bt = bob_time.get(v)
            if bt is None or alice_time < bt:
                share = amount[v]
            elif alice_time == bt:
                share = amount[v] // 2
            else:
                share = 0
            income += share
        best = income if best is None else max(best, income)
    return best
