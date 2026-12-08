def min_cost(max_time: int, edges: list[list[int]], passing_fees: list[int]) -> int:
    n = len(passing_fees)
    unreached = -1
    # best[t][c]: the least toll paid so far to stand in city c after exactly t minutes.
    best = [[unreached] * n for _ in range(max_time + 1)]
    best[0][0] = passing_fees[0]
    adj = [[] for _ in range(n)]
    for x, y, t in edges:
        adj[x].append((y, t))
        adj[y].append((x, t))
    for now in range(max_time + 1):
        row = best[now]
        for city in range(n):
            paid = row[city]
            if paid == unreached:
                continue
            for nxt, t in adj[city]:
                arrive = now + t
                if arrive > max_time:
                    continue
                toll = paid + passing_fees[nxt]
                slot = best[arrive]
                if slot[nxt] == unreached or toll < slot[nxt]:
                    slot[nxt] = toll
    answers = [best[t][n - 1] for t in range(max_time + 1) if best[t][n - 1] != unreached]
    return min(answers) if answers else -1
