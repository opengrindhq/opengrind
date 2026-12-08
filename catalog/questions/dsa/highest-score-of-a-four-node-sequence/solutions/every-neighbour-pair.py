def maximum_score(scores: list[int], edges: list[list[int]]) -> int:
    n = len(scores)
    neighbours = [[] for _ in range(n)]
    for a, b in edges:
        neighbours[a].append(b)
        neighbours[b].append(a)
    answer = -1
    for a, b in edges:
        for u, v in ((a, b), (b, a)):
            # u and v are the middle pair: x is next to u, y is next to v.
            for x in neighbours[u]:
                if x == v:
                    continue
                for y in neighbours[v]:
                    if y == u or y == x:
                        continue
                    answer = max(answer, scores[x] + scores[u] + scores[v] + scores[y])
    return answer
