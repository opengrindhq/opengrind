def data_transfer_order(values: list[int], parents: list[int], queries: list[list[int]]) -> list[int]:
    n = len(values)
    adj = [[] for _ in range(n)]
    for child, parent in enumerate(parents):
        if parent >= 0:
            adj[child].append(parent)
            adj[parent].append(child)
    for nbrs in adj:
        nbrs.sort(key=lambda v: values[v])
    orders = {}
    answers = []
    for start, k in queries:
        if start not in orders:
            order = []
            stack = [(start, -1)]
            while stack:
                node, came_from = stack.pop()
                order.append(values[node])
                # Push the largest neighbour first so the smallest is popped next.
                for nxt in reversed(adj[node]):
                    if nxt != came_from:
                        stack.append((nxt, node))
            orders[start] = order
        answers.append(orders[start][k - 1])
    return answers
