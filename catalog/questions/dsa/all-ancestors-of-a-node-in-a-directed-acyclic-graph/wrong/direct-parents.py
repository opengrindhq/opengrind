def get_ancestors(n: int, edges: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: lists only the nodes with a link straight into each node.
    answer = [[] for _ in range(n)]
    for u, v in edges:
        answer[v].append(u)
    return [sorted(a) for a in answer]
