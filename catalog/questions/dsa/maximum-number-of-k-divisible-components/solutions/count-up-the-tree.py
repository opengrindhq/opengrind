def max_k_divisible_components(n, edges, values, k):
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
    # Walk the tree from node 0 without recursion, so a long path can't run out of stack.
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
    # Reversed, every child comes before its parent.
    rem = [v % k for v in values]
    count = 0
    for node in reversed(order):
        p = parent[node]
        left = rem[node]  # complete: every node below has been taken already
        if left == 0:
            count += 1  # a finished piece: it can be cut off, and adds nothing to its parent
        elif p != -1:
            total = rem[p] + left
            rem[p] = total % k
    return count
