from collections import deque


def minimum_total_price(n: int, edges: list[list[int]], price: list[int], trips: list[list[int]]) -> int:
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)

    # How many trips pass through each node, both ends included.
    count = [0] * n
    for start, end in trips:
        back = {start: None}
        queue = deque([start])
        while queue:
            u = queue.popleft()
            for w in adj[u]:
                if w not in back:
                    back[w] = u
                    queue.append(w)
        v = end
        while v is not None:
            count[v] += 1
            v = back[v]

    # Root the tree at 0 and visit children before parents.
    parent = [-1] * n
    order = []
    seen = [False] * n
    seen[0] = True
    stack = [0]
    while stack:
        u = stack.pop()
        order.append(u)
        for w in adj[u]:
            if not seen[w]:
                seen[w] = True
                parent[w] = u
                stack.append(w)

    # keep[u]: least total for u's subtree when u is not halved. halved[u]: the same when u is halved.
    keep = [0] * n
    halved = [0] * n
    for u in reversed(order):
        keep[u] = count[u] * price[u]
        halved[u] = count[u] * price[u] // 2
        for w in adj[u]:
            if w != parent[u]:
                keep[u] += min(keep[w], halved[w])
                halved[u] += keep[w]
    return min(keep[0], halved[0])
