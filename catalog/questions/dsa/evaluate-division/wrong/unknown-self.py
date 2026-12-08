def calc_equation(equations, values, queries):
    # Wrong on purpose: a name divided by itself is always 1.0, even when no equation names it.
    graph = {}
    for (a, b), value in zip(equations, values):
        graph.setdefault(a, []).append((b, value))
        graph.setdefault(b, []).append((a, 1.0 / value))

    def ratio_between(start, goal):
        if start == goal:
            return 1.0
        if start not in graph:
            return -1.0
        stack = [(start, 1.0)]
        seen = {start}
        while stack:
            node, carried = stack.pop()
            if node == goal:
                return carried
            for nxt, step in graph[node]:
                if nxt not in seen:
                    seen.add(nxt)
                    stack.append((nxt, carried * step))
        return -1.0

    return [ratio_between(c, d) for c, d in queries]
