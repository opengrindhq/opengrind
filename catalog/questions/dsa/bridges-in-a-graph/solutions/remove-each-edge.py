def find_bridges(n: int, edges: list[list[int]]) -> list[list[int]]:
    found = []
    for skip in range(len(edges)):
        adj = [[] for _ in range(n)]
        for idx, (a, b) in enumerate(edges):
            if idx != skip:
                adj[a].append(b)
                adj[b].append(a)
        seen = [False] * n
        seen[0] = True
        stack = [0]
        while stack:
            v = stack.pop()
            for to in adj[v]:
                if not seen[to]:
                    seen[to] = True
                    stack.append(to)
        if not all(seen):
            a, b = edges[skip]
            found.append([min(a, b), max(a, b)])
    found.sort()
    return found
