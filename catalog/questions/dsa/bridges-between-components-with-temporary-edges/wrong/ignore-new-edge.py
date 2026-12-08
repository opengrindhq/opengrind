def max_bridges_on_path(n: int, edges: list[list[int]], queries: list[list[int]]) -> list[int]:
    # Wrong on purpose: the temporary edge is ignored, so the answer is the number of original bridges between C and D.
    def connected(skip: int, s: int, t: int) -> bool:
        adj = [[] for _ in range(n)]
        for i, (u, v) in enumerate(edges):
            if i != skip:
                adj[u].append(v)
                adj[v].append(u)
        seen = [False] * n
        seen[s] = True
        stack = [s]
        while stack:
            x = stack.pop()
            for y in adj[x]:
                if not seen[y]:
                    seen[y] = True
                    stack.append(y)
        return seen[t]

    answers = []
    for A, B, C, D in queries:
        count = 0
        for i in range(len(edges)):
            if not connected(i, C, D):
                count += 1
        answers.append(count)
    return answers
