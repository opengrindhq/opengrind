def sum_of_distances_in_tree(n: int, edges: list[list[int]]) -> list[int]:
    # Wrong on purpose: the same rerooting, but the totals are passed on in label order, not from the root outward.
    adj: list[list[int]] = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)

    parent = [-1] * n
    depth = [0] * n
    seen = [False] * n
    seen[0] = True
    order = [0]
    for u in order:
        for v in adj[u]:
            if not seen[v]:
                seen[v] = True
                parent[v] = u
                depth[v] = depth[u] + 1
                order.append(v)

    size = [1] * n
    for u in reversed(order[1:]):
        size[parent[u]] += size[u]

    answer = [0] * n
    answer[0] = sum(depth)
    for u in range(1, n):
        answer[u] = answer[parent[u]] + n - 2 * size[u]
    return answer
