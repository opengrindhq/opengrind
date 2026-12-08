def max_target_nodes(edges1: list[list[int]], edges2: list[list[int]], k: int) -> list[int]:
    n = len(edges1) + 1
    m = len(edges2) + 1
    answers = []
    for i in range(n):
        best = 0
        for j in range(m):
            # Link i to second-tree node j, then search the combined tree from i.
            graph = [[] for _ in range(n + m)]
            for a, b in edges1:
                graph[a].append(b)
                graph[b].append(a)
            for u, v in edges2:
                graph[n + u].append(n + v)
                graph[n + v].append(n + u)
            graph[i].append(n + j)
            graph[n + j].append(i)
            dist = [-1] * (n + m)
            dist[i] = 0
            order = [i]
            for node in order:
                if dist[node] == k:
                    continue
                for nxt in graph[node]:
                    if dist[nxt] < 0:
                        dist[nxt] = dist[node] + 1
                        order.append(nxt)
            best = max(best, len(order))
        answers.append(best)
    return answers
