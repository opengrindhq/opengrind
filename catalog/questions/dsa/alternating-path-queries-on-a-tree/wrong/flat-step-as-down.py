def alternating_path_queries(heights: list[int], edges: list[int], queries: list[int]) -> list[bool]:
    # Wrong on purpose: a flat step counts as a down step, so a flat step between two up steps passes.
    n = len(heights)
    heights = list(heights)
    adj = [[] for _ in range(n)]
    for i in range(0, len(edges), 2):
        adj[edges[i]].append(edges[i + 1])
        adj[edges[i + 1]].append(edges[i])
    answers = []
    for i in range(0, len(queries), 3):
        kind, x, y = queries[i], queries[i + 1], queries[i + 2]
        if kind == 1:
            heights[x] = y
            continue
        prev = [-1] * n
        prev[x] = x
        todo = [x]
        while todo:
            v = todo.pop()
            for w in adj[v]:
                if prev[w] == -1:
                    prev[w] = v
                    todo.append(w)
        path = [y]
        while path[-1] != x:
            path.append(prev[path[-1]])
        path.reverse()
        vals = [heights[v] for v in path]
        ok = True
        for j in range(1, len(vals) - 1):
            up_before = vals[j] > vals[j - 1]
            up_after = vals[j + 1] > vals[j]
            if up_before == up_after:
                ok = False
        answers.append(ok)
    return answers
