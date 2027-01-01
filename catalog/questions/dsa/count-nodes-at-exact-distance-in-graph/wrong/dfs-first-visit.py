def count_at_distance(n: int, edges: list[list[int]], queries: list[list[int]]) -> list[int]:
    # Wrong on purpose: depth first search, recording the depth of the first visit to each node.
    adj = [[] for _ in range(n + 1)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)
    answers = []
    for s, t in queries:
        depth = {s: 0}

        def visit(u):
            for w in adj[u]:
                if w not in depth:
                    far = depth[u] + 1
                    depth[w] = far
                    visit(w)

        visit(s)
        answers.append(sum(1 for d in depth.values() if d == t))
    return answers
