from collections import deque


def eventual_safe_nodes(graph):
    n = len(graph)
    # incoming[v] lists the nodes with an arrow to v. pending[u] counts the arrows out of u
    # that still lead to nodes not yet known to be safe.
    incoming = [[] for _ in range(n)]
    pending = [len(graph[u]) for u in range(n)]
    for u in range(n):
        for v in graph[u]:
            incoming[v].append(u)
    queue = deque(u for u in range(n) if pending[u] == 0)
    safe = [False] * n
    while queue:
        v = queue.popleft()
        safe[v] = True
        for u in incoming[v]:
            pending[u] -= 1
            if pending[u] == 0:
                queue.append(u)
    return [u for u in range(n) if safe[u]]
