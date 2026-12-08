def maximum_score(scores: list[int], edges: list[list[int]]) -> int:
    n = len(scores)
    neighbours = [[] for _ in range(n)]
    for a, b in edges:
        neighbours[a].append(b)
        neighbours[b].append(a)
    # Two other nodes can rule out at most two of a node's neighbours, so three candidates are enough.
    best = [sorted(ns, key=lambda x: scores[x], reverse=True)[:3] for ns in neighbours]
    answer = -1
    for a, b in edges:
        for u, v in ((a, b), (b, a)):
            # u and v are the middle pair: x is next to u, y is next to v.
            for x in best[u]:
                if x == v:
                    continue
                for y in best[v]:
                    if y == u or y == x:
                        continue
                    answer = max(answer, scores[x] + scores[u] + scores[v] + scores[y])
    return answer
