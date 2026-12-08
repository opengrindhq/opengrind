def minimum_cost(n: int, edges: list[list[int]], query: list[list[int]]) -> list[int]:
    adj = [[] for _ in range(n)]
    for u, v, _ in edges:
        adj[u].append(v)
        adj[v].append(u)
    answers = []
    for s, t in query:
        # Explore everything reachable from s for each query.
        seen = [False] * n
        seen[s] = True
        stack = [s]
        while stack:
            x = stack.pop()
            for y in adj[x]:
                if not seen[y]:
                    seen[y] = True
                    stack.append(y)
        if not seen[t]:
            answers.append(-1)
            continue
        # Every link in the reachable piece can be walked, so the cheapest walk uses all of them.
        cost = (1 << 17) - 1
        for u, _, w in edges:
            if seen[u]:
                cost &= w
        answers.append(cost)
    return answers
