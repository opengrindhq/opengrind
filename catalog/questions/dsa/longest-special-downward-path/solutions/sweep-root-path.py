from bisect import bisect_left, insort


def longest_special_path(edges: list[list[int]], nums: list[int]) -> list[int]:
    n = len(nums)
    adj = [[] for _ in range(n)]
    for u, v, length in edges:
        adj[u].append((v, length))
        adj[v].append((u, length))
    parent = [-1] * n
    dist = [0] * n  # length from the root down to the node
    path: list[int] = []  # the nodes from the root down to the current node, one at each depth
    copies: dict[int, list[int]] = {}  # value -> depths of its copies on the current path, in order
    saved_triple = [0] * n
    pair_limits: list[int] = []  # sorted: for each value on the path at least twice, the depth of its second-latest copy
    triple_limit = -1  # deepest depth of a value's third-latest copy on the current path
    best_len, best_nodes = -1, 0
    stack = [0]  # a node to enter, or ~node to leave it
    while stack:
        v = stack.pop()
        if v >= 0:
            d = len(path)  # v's depth
            path.append(v)
            lst = copies.setdefault(nums[v], [])
            k = len(lst)
            saved_triple[v] = triple_limit
            if k >= 2:
                del pair_limits[bisect_left(pair_limits, lst[-2])]
                triple_limit = max(triple_limit, lst[-2])
            if k >= 1:
                insort(pair_limits, lst[-1])
            lst.append(d)
            # second_pair: the second deepest pair limit. Starting at or above it puts two values in twice.
            second_pair = pair_limits[-2] if len(pair_limits) >= 2 else -1
            low = max(triple_limit, second_pair) + 1
            top = path[low]  # the highest node a special path down to v can start from
            length = dist[v] - dist[top]
            nodes = d - low + 1
            if length > best_len or (length == best_len and nodes < best_nodes):
                best_len, best_nodes = length, nodes
            stack.append(~v)
            for u, w in adj[v]:
                if u != parent[v]:
                    parent[u] = v
                    dist[u] = dist[v] + w
                    stack.append(u)
        else:
            v = ~v
            path.pop()
            lst = copies[nums[v]]
            lst.pop()
            k = len(lst)
            if k >= 1:
                del pair_limits[bisect_left(pair_limits, lst[-1])]
            if k >= 2:
                insort(pair_limits, lst[-2])
            triple_limit = saved_triple[v]
    return [best_len, best_nodes]
