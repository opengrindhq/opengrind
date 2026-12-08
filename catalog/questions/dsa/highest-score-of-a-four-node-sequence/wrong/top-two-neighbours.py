def maximum_score(scores: list[int], edges: list[list[int]]) -> int:
    # Wrong on purpose: only the two best neighbours of each node are kept.
    n = len(scores)
    neighbours = [[] for _ in range(n)]
    for a, b in edges:
        neighbours[a].append(b)
        neighbours[b].append(a)
    best = [sorted(ns, key=lambda x: scores[x], reverse=True)[:2] for ns in neighbours]
    answer = -1
    for a, b in edges:
        for u, v in ((a, b), (b, a)):
            for x in best[u]:
                if x == v:
                    continue
                for y in best[v]:
                    if y == u or y == x:
                        continue
                    answer = max(answer, scores[x] + scores[u] + scores[v] + scores[y])
    return answer
