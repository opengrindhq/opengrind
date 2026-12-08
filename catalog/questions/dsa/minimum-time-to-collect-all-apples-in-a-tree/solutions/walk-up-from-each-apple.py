from collections import deque


def min_time(n: int, edges: list[list[int]], has_apple: list[bool]) -> int:
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
    # Parent of every vertex when the tree is rooted at 0.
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
    # Every vertex whose edge up to its parent must be walked, once for each apple below it.
    paid = set()
    for v in range(n):
        if has_apple[v]:
            u = v
            while u != 0:
                paid.add(u)
                u = parent[u]
    return 2 * len(paid)
