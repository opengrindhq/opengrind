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

    # size[u] is the number of nodes in the subtree under u.
    size = [1] * n
    for u in reversed(order[1:]):
        size[parent[u]] += size[u]

    answer = [0] * n
    answer[0] = sum(depth)
    for u in order[1:]:
        # Moving across the edge into u brings size[u] nodes one step closer and the other n - size[u] one step further.
        answer[u] = answer[parent[u]] + n - 2 * size[u]
    return answer
