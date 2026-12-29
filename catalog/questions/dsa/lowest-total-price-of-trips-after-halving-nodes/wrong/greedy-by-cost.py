from collections import deque


def minimum_total_price(n: int, edges: list[list[int]], price: list[int], trips: list[list[int]]) -> int:
    # Wrong on purpose: halves nodes greedily, largest total cost first, skipping a node next to a halved one.
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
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
    cost = [count[v] * price[v] for v in range(n)]
    total = sum(cost)
    halved = [False] * n
    for v in sorted(range(n), key=lambda v: -cost[v]):
        if not any(halved[w] for w in adj[v]):
            halved[v] = True
            saved = cost[v] // 2
            total -= saved
    return total
