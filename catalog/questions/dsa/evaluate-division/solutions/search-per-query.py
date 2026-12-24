def calc_equation(equations: list[list[str]], values: list[float], queries: list[list[str]]) -> list[float]:
    graph = {}
    for (a, b), value in zip(equations, values):
        inverse = 1.0 / value
        graph.setdefault(a, []).append((b, value))
        graph.setdefault(b, []).append((a, inverse))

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
                for nxt, step in graph[node]:
                    product = carried * step
                    if nxt not in seen:
                        seen.add(nxt)
                        stack.append((nxt, product))
        answers.append(answer)
    return answers
