def longest_special_path(edges: list[list[int]], nums: list[int]) -> list[int]:
    n = len(nums)
    adj = [[] for _ in range(n)]
    for u, v, length in edges:
        adj[u].append((v, length))
        adj[v].append((u, length))
    parent = [-1] * n
    dist = [0] * n  # length from the root down to the node
    order = [0]
    for v in order:
        for u, length in adj[v]:
            if u != parent[v]:
                parent[u] = v
                dist[u] = dist[v] + length
                order.append(u)

    best_len, best_nodes = 0, 1
    for v in range(n):
        counts: dict[int, int] = {}
        twice = 0  # how many values this walk has met twice
        path: list[int] = []  # the nodes of the longest special path ending at v, from v up
        node = v
        while node != -1:
            value = nums[node]
            count = counts.get(value, 0) + 1
            counts[value] = count
            if count == 2:
                twice += 1
            if count == 3 or twice == 2:
                break
            path.append(node)
            node = parent[node]
        top = path[-1]
        length = dist[v] - dist[top]
        nodes = len(path)
        if length > best_len or (length == best_len and nodes < best_nodes):
            best_len, best_nodes = length, nodes
    return [best_len, best_nodes]
