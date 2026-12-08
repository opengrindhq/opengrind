def max_k_divisible_components(n, edges, values, k):
    # Wrong on purpose: a leaf is never counted as a piece of its own.
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
    parent = [-1] * n
    seen = [False] * n
    seen[0] = True
    order = []
    pending = [0]
    while pending:
        node = pending.pop()
        order.append(node)
        for nxt in adj[node]:
            if not seen[nxt]:
                seen[nxt] = True
                parent[nxt] = node
                pending.append(nxt)
    rem = [v % k for v in values]
    count = 0
    for node in reversed(order):
        if rem[node] == 0:
            if node == 0 or len(adj[node]) > 1:
                count += 1
        elif parent[node] != -1:
            rem[parent[node]] = (rem[parent[node]] + rem[node]) % k
    return count
