def calc_equation(equations, values, queries):
    # Wrong on purpose: each equation is followed only in the direction it was written.
    graph = {}
    for (a, b), value in zip(equations, values):
        graph.setdefault(a, []).append((b, value))

    def ratio_between(start, goal):
        if start not in graph:
            return -1.0
        stack = [(start, 1.0)]
        seen = {start}
        while stack:
            node, carried = stack.pop()
            if node == goal:
                return carried
            for nxt, step in graph.get(node, []):
                if nxt not in seen:
                    seen.add(nxt)
                    stack.append((nxt, carried * step))
        return -1.0

    return [ratio_between(c, d) for c, d in queries]
