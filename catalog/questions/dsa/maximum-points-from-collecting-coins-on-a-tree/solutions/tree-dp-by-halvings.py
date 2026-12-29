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
        below = total[v]
        # Each list has one entry for every number of halvings d above v.
        left = [coins[v] >> d for d in range(LEVELS)]
        first = [left[d] - k + below[d] for d in range(LEVELS)]
        second = [(left[d] >> 1) + below[min(d + 1, LEVELS - 1)] for d in range(LEVELS)]
        best = [max(first[d], second[d]) for d in range(LEVELS)]  # best score for v's whole subtree
        if v == 0:
            answer = best[0]
        if parent[v] >= 0:
            up = total[parent[v]]
            for d in range(LEVELS):
                up[d] += best[d]
    return answer
