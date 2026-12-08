from collections import deque


def most_profitable_path(edges: list[list[int]], bob: int, amount: list[int]) -> int:
    # Wrong on purpose: at each step Alice walks into the child with the biggest gate, without looking further ahead.
    n = len(amount)
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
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
    bob_time = {}
    v, t = bob, 0
    while v != -1:
        bob_time[v] = t
        t += 1
        v = parent[v]

    def share(node, when):
        bt = bob_time.get(node)
        if bt is None or when < bt:
            return amount[node]
        if when == bt:
            return amount[node] // 2
        return 0

    node, when = 0, 0
    income = share(node, when)
    while True:
        children = [w for w in adj[node] if w != parent[node]]
        if not children:
            break
        node = max(children, key=lambda w: amount[w])
        when += 1
        income += share(node, when)
    return income
