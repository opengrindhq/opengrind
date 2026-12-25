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
    # paid holds the lower end of every edge that must be walked. The start is never in it.
    paid = set()
    for v in range(n):
        if has_apple[v]:
            u = v
            while u != 0:
                child = u
                u = parent[child]
                paid.add(child)
    seconds = 2 * len(paid)
    return seconds
