def longest_special_path(edges: list[list[int]], nums: list[int]) -> list[int]:
    # Wrong on purpose: a value that repeats ends the walk, though one repeat is allowed.
    n = len(nums)
    adj = [[] for _ in range(n)]
    for u, v, length in edges:
        adj[u].append((v, length))
        adj[v].append((u, length))
    parent = [-1] * n
    depth = [0] * n
    dist = [0] * n
    order = [0]
    seen = [False] * n
    seen[0] = True
    for v in order:
        for u, length in adj[v]:
            if not seen[u]:
                seen[u] = True
                parent[u] = v
                depth[u] = depth[v] + 1
                dist[u] = dist[v] + length
                order.append(u)
    best = [0, 1]
    for v in range(n):
        values: set[int] = set()
        node = v
        while node != -1 and nums[node] not in values:
            values.add(nums[node])
            length = dist[v] - dist[node]
            nodes = depth[v] - depth[node] + 1
            if length > best[0] or (length == best[0] and nodes < best[1]):
                best = [length, nodes]
            node = parent[node]
    return best
