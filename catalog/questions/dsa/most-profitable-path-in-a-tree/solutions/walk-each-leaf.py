from collections import deque


def most_profitable_path(edges: list[list[int]], bob: int, amount: list[int]) -> int:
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

    best = None
    for leaf in range(1, n):
        if len(adj[leaf]) != 1:
            continue
        # Walk up from the leaf to node 0, adding each gate's share for Alice.
        path = []
        v = leaf
        while v != -1:
            path.append(v)
            v = parent[v]
        income = 0
        for steps_from_root, v in enumerate(reversed(path)):
            bt = bob_time.get(v)
            if bt is None or steps_from_root < bt:
                income += amount[v]
            elif steps_from_root == bt:
                income += amount[v] // 2
        best = income if best is None else max(best, income)
    return best
