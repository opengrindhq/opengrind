def minimum_cost(n: int, edges: list[list[int]], query: list[list[int]]) -> list[int]:
    # Wrong on purpose: reports the lightest link in the piece, as if the cost were a minimum instead of an AND.
    adj = [[] for _ in range(n)]
    for u, v, w in edges:
        adj[u].append((v, w))
        adj[v].append((u, w))
    answers = []
    for s, t in query:
        seen = [False] * n
        seen[s] = True
        stack = [s]
        while stack:
            x = stack.pop()
            for y, _ in adj[x]:
                if not seen[y]:
                    seen[y] = True
                    stack.append(y)
        if not seen[t]:
            answers.append(-1)
            continue
        answers.append(min(w for u, _, w in edges if seen[u]))
    return answers
