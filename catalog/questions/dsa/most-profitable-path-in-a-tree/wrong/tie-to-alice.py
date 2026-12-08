from collections import deque


def most_profitable_path(edges: list[list[int]], bob: int, amount: list[int]) -> int:
    # Wrong on purpose: when both walkers reach a gate together, Alice takes the whole amount.
    n = len(amount)
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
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
    bob_time = {}
    v, t = bob, 0
    while v != -1:
        bob_time[v] = t
        t += 1
        v = parent[v]
    income = [0] * n
    best = None
    for v in order:
        bt = bob_time.get(v)
        if bt is None or depth[v] <= bt:
            share = amount[v]
        else:
            share = 0
        income[v] = share + (income[parent[v]] if parent[v] != -1 else 0)
        if v != 0 and len(adj[v]) == 1:
            best = income[v] if best is None else max(best, income[v])
    return best
