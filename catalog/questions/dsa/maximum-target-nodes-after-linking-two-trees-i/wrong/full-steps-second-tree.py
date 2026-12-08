def max_target_nodes(edges1: list[list[int]], edges2: list[list[int]], k: int) -> list[int]:
    # Wrong on purpose: the second tree gets k steps, forgetting that the new edge uses one of them.
    first = reach_counts(edges1, k)
    best = max(reach_counts(edges2, k))
    return [count + best for count in first]


def reach_counts(edges: list[list[int]], limit: int) -> list[int]:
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
