def max_bridges_on_path(n: int, edges: list[list[int]], queries: list[list[int]]) -> list[int]:
    # Wrong on purpose: takes away every bridge between A and B, even those that are not on the way from C to D.
    adj = [[] for _ in range(n)]
    for i, (u, v) in enumerate(edges):
        adj[u].append((v, i))
        adj[v].append((u, i))

    def reach(s: int, skip: int) -> list[bool]:
        seen = [False] * n
        seen[s] = True
        stack = [s]
        while stack:
            x = stack.pop()
            for y, i in adj[x]:
                if i != skip and not seen[y]:
                    seen[y] = True
                    stack.append(y)
        return seen

    answers = []
    for A, B, C, D in queries:
        from_a = [reach(A, i)[B] for i in range(len(edges))]
        from_c = [reach(C, i)[D] for i in range(len(edges))]
        answers.append(max(0, from_c.count(False) - from_a.count(False)))
    return answers
