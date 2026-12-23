from collections import deque


def eventual_safe_nodes(graph):
    n = len(graph)
    # incoming[v] lists the nodes with an arrow to v. pending[u] counts the arrows out of u
    # that still lead to nodes not yet known to be safe.
    incoming = [[] for _ in range(n)]
    pending = [len(graph[u]) for u in range(n)]
    for u in range(n):
        for target in graph[u]:
            incoming[target].append(u)
    ready = deque(u for u in range(n) if pending[u] == 0)
    safe = [False] * n
    while ready:
        v = ready.popleft()
        safe[v] = True
        for u in incoming[v]:
            pending[u] -= 1
            if pending[u] == 0:
                ready.append(u)
    return [u for u in range(n) if safe[u]]
