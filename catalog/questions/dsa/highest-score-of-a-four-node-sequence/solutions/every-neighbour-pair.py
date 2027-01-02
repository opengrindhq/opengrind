def maximum_score(scores: list[int], edges: list[list[int]]) -> int:
    n = len(scores)
    neighbours = [[] for _ in range(n)]
    for p, q in edges:
        neighbours[p].append(q)
        neighbours[q].append(p)
    answer = -1
    for a, b in edges:
        here, path = -1, []  # the best sequence with a and b in the middle
        for u, v in ((a, b), (b, a)):
            # u and v are the middle pair: x is next to u, y is next to v.
            for x in neighbours[u]:
                if x == v:
                    continue
                for y in neighbours[v]:
                    if y == u or y == x:
                        continue
                    total = scores[x] + scores[u] + scores[v] + scores[y]
                    if total > here:
                        here, path = total, [x, u, v, y]
        answer = max(answer, here)
    return answer
