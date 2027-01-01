def alternating_path_queries(heights: list[int], edges: list[int], queries: list[int]) -> list[bool]:
    n = len(heights)
    heights = list(heights)
    adj = [[] for _ in range(n)]
    for i in range(0, len(edges), 2):
        adj[edges[i]].append(edges[i + 1])
        adj[edges[i + 1]].append(edges[i])

    # Root the tree at city 0, so every other city has one parent to climb to.
    parent = [-1] * n
    depth = [0] * n
    order = [0]
    for v in order:
        for w in adj[v]:
            if w != parent[v]:
                parent[w], depth[w] = v, depth[v] + 1
                order.append(w)

    answers = []
    for q in range(0, len(queries), 3):
        kind, x, y = queries[q], queries[q + 1], queries[q + 2]
        if kind == 1:
            heights[x] = y
            continue
        # Climb from both ends, always from the deeper one, until they meet.
        front, back = [x], []
        while x != y:
            if depth[x] >= depth[y]:
                x = parent[x]
                front.append(x)
            else:
                back.append(y)
                y = parent[y]
        # back was collected from the far end, so turn it round.
        path = front + back[::-1]
        ok, last = True, 0
        for i in range(1, len(path)):
            prev, here = path[i - 1], path[i]
            step = (heights[here] > heights[prev]) - (heights[here] < heights[prev])
            if step == 0 or step == last:
                ok = False
                break
            last = step
        answers.append(ok)
    return answers
