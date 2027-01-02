def mark_shortest_edges(n: int, edges: list[list[int]]) -> list[bool]:
    adj = [[] for _ in range(n)]
    for i, (a, b, w) in enumerate(edges):
        adj[a].append((b, w, i))
        adj[b].append((a, w, i))

    best = float("inf")
    answer = [False] * len(edges)
    route = [0] * n
    used = [0] * n

    def finish(depth: int, total: int) -> None:
        nonlocal best, answer
        if total < best:
            best = total
            answer = [False] * len(edges)
        if total == best:
            for k in range(depth):
                answer[used[k]] = True

    def walk(node: int, depth: int, total: int) -> None:
        if node == n - 1:
            finish(depth, total)
            return
        for v, w, i in adj[node]:
            if v in route[:depth + 1]:
                continue
            used[depth] = i
            route[depth + 1] = v
            walk(v, depth + 1, total + w)

    walk(0, 0, 0)
    return answer
