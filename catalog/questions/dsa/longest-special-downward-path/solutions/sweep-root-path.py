from bisect import bisect_left, insort


def longest_special_path(edges: list[list[int]], nums: list[int]) -> list[int]:
    n = len(nums)
    adj = [[] for _ in range(n)]
    for u, v, length in edges:
        adj[u].append((v, length))
        adj[v].append((u, length))
    parent = [-1] * n
    depth = [0] * n
    dist = [0] * n  # length from the root down to the node
    path_dist = [0] * n  # path_dist[d] is the length from the root down to the node at depth d on the current path
    copies: dict[int, list[int]] = {}  # value -> depths of its copies on the current path, in order
    saved_triple = [0] * n
    pair_limits: list[int] = []  # sorted: for each value seen twice, the depth of its second-latest copy
    triple_limit = -1  # deepest depth of a value's third-latest copy on the current path
    best_len, best_nodes = -1, 0
    stack = [0]  # a node to enter, or ~node to leave it
    while stack:
        item = stack.pop()
        if item >= 0:
            v = item
            d = depth[v]
            path_dist[d] = dist[v]
            lst = copies.setdefault(nums[v], [])
            k = len(lst)
            saved_triple[v] = triple_limit
            if k >= 2:
                del pair_limits[bisect_left(pair_limits, lst[-2])]
                triple_limit = max(triple_limit, lst[-2])
            if k >= 1:
                insort(pair_limits, lst[-1])
            lst.append(d)
            # The window [low, d] is special exactly when low is past both limits.
            second_pair = pair_limits[-2] if len(pair_limits) >= 2 else -1
            low = max(triple_limit, second_pair) + 1
            length = dist[v] - path_dist[low]
            nodes = d - low + 1
            if length > best_len or (length == best_len and nodes < best_nodes):
                best_len, best_nodes = length, nodes
            stack.append(~v)
            for u, w in adj[v]:
                if u != parent[v]:
                    parent[u] = v
                    depth[u] = d + 1
                    dist[u] = dist[v] + w
                    stack.append(u)
        else:
            v = ~item
            lst = copies[nums[v]]
            lst.pop()
            k = len(lst)
            if k >= 1:
                del pair_limits[bisect_left(pair_limits, lst[-1])]
            if k >= 2:
                insort(pair_limits, lst[-2])
            triple_limit = saved_triple[v]
    return [best_len, best_nodes]
