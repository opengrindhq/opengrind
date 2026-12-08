from collections import deque


def min_product_path(n: int, edges: list[list[int]], src: int, dest: int) -> int:
    # Wrong on purpose: the first path found to the destination is taken, however heavy it is.
    adj = [[] for _ in range(n)]
    for u, v, w in edges:
        adj[u].append((v, w))
    prod = [0] * n
    seen = [False] * n
    seen[src] = True
    prod[src] = 1
    queue = deque([src])
    while queue:
        u = queue.popleft()
        for v, w in adj[u]:
            if not seen[v]:
                seen[v] = True
                prod[v] = prod[u] * w
                queue.append(v)
    return prod[dest] if seen[dest] else -1
