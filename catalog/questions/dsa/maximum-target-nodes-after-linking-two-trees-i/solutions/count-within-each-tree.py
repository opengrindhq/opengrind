def max_target_nodes(edges1: list[list[int]], edges2: list[list[int]], k: int) -> list[int]:
    first = reach_counts(edges1, k)
    # The new edge is one step, so the second tree only has k - 1 steps left. With k = 0 it adds nothing.
    best = max(reach_counts(edges2, k - 1)) if k > 0 else 0
    return [count + best for count in first]


def reach_counts(edges: list[list[int]], limit: int) -> list[int]:
    # For every node, how many nodes lie within `limit` steps of it, the node itself included.
    size = len(edges) + 1
    graph = [[] for _ in range(size)]
    for a, b in edges:
        graph[a].append(b)
        graph[b].append(a)
    counts = []
    for source in range(size):
        dist = [-1] * size
        dist[source] = 0
        order = [source]
        for node in order:
            if dist[node] == limit:
                continue
            for nxt in graph[node]:
                if dist[nxt] < 0:
                    dist[nxt] = dist[node] + 1
                    order.append(nxt)
        counts.append(len(order))
    return counts
