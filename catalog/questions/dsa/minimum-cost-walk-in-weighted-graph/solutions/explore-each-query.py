def minimum_cost(n: int, edges: list[list[int]], query: list[list[int]]) -> list[int]:
    # Every weight is below 2^17, so ANDing a weight into 17 set bits gives that weight.
    all_bits = (1 << 17) - 1
    adj = [[] for _ in range(n)]
    for u, v, _ in edges:
        adj[u].append(v)
        adj[v].append(u)
    answers = []
    for s, t in query:
        # Find everything reachable from s, again for each query.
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
        # A walk can use every link in the reachable piece, and each one can only clear bits.
        cost = all_bits
        for u, v, w in edges:
            if seen[u]:
                cost &= w
        answers.append(cost)
    return answers
