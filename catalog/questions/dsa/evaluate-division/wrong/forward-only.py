def calc_equation(equations, values, queries):
    # Wrong on purpose: each equation is followed only in the direction it was written.
    graph = {}
    for (a, b), value in zip(equations, values):
        graph.setdefault(a, []).append((b, value))

    answers = []
    for start, goal in queries:
        answer = -1.0
        if start in graph:
            stack = [(start, 1.0)]
            seen = {start}
            while stack:
                node, carried = stack.pop()
                if node == goal:
                    answer = carried
                    break
                for nxt, step in graph.get(node, []):
                    if nxt not in seen:
                        seen.add(nxt)
                        stack.append((nxt, carried * step))
        answers.append(answer)
    return answers
