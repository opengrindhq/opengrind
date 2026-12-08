from collections import deque


def most_profitable_path(edges: list[list[int]], bob: int, amount: list[int]) -> int:
    # Wrong on purpose: counts every gate on Alice's path at full value, as if Bob never walked.
    n = len(amount)
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
    parent = [-1] * n
    income = [0] * n
    seen = [False] * n
    seen[0] = True
    income[0] = amount[0]
    best = None
    queue = deque([0])
    while queue:
        v = queue.popleft()
        if v != 0 and len(adj[v]) == 1:
            best = income[v] if best is None else max(best, income[v])
        for w in adj[v]:
            if not seen[w]:
                seen[w] = True
                parent[w] = v
                income[w] = income[v] + amount[w]
                queue.append(w)
    return best
