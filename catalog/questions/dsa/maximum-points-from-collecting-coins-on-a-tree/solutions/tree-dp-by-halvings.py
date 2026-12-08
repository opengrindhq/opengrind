def maximum_points(edges: list[list[int]], coins: list[int], k: int) -> int:
    n = len(coins)
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
    parent = [-1] * n
    seen = [False] * n
    seen[0] = True
    order = []
    stack = [0]
    while stack:
        v = stack.pop()
        order.append(v)
        for w in adj[v]:
            if not seen[w]:
                seen[w] = True
                parent[w] = v
                stack.append(w)

    # Coins are at most 10^4 < 2^14, so after 14 halvings a node holds nothing and the cap is exact.
    LEVELS = 15
    total = [[0] * LEVELS for _ in range(n)]  # total[v][d]: best sum over v's children when d halvings sit above them
    answer = 0
    for v in reversed(order):
        row = [0] * LEVELS  # row[d]: best score for v's subtree when d halvings sit above v
        for d in range(LEVELS):
            cur = coins[v] >> d
            keep = cur - k + total[v][d]
            halve = (cur >> 1) + total[v][min(d + 1, LEVELS - 1)]
            row[d] = max(keep, halve)
        if v == 0:
            answer = row[0]
        if parent[v] >= 0:
            up = total[parent[v]]
            for d in range(LEVELS):
                up[d] += row[d]
    return answer
