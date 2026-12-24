def find_min_height_trees(n: int, edges: list[list[int]]) -> list[int]:
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)

    heights = []
    for root in range(n):
        # Walk outward from this root, so nodes join `order` from nearest to farthest.
        depth = [-1] * n
        depth[root] = 0
        order = [root]
        for node in order:
            for neighbour in adj[node]:
                if depth[neighbour] == -1:
                    depth[neighbour] = depth[node] + 1
                    order.append(neighbour)
        far = order[-1]
        height = depth[far]
        heights.append(height)

    best = min(heights)
    return [root for root in range(n) if heights[root] == best]
