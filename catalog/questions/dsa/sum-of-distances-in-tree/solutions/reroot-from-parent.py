def sum_of_distances_in_tree(n: int, edges: list[list[int]]) -> list[int]:
    adj: list[list[int]] = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)

    # Walk the tree from node 0, level by level, so no recursion is needed.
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

    # size[u] counts u and every node below it. Going backwards, u is complete before it is added to its parent.
    size = [1] * n
    for u in reversed(order[1:]):
        p = parent[u]
        size[p] += size[u]

    answer = [0] * n
    answer[0] = sum(depth)
    for u in order[1:]:
        # Crossing the edge from p to u brings u's side one step closer and takes every other node one step further.
        p = parent[u]
        closer = size[u]
        further = n - closer
        answer[u] = answer[p] + further - closer
    return answer
