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
            came_from = [-1] * n
            stack = [start]
            while stack:
                node = stack.pop()
                back = came_from[node]  # the neighbour that passed the data here
                order.append(values[node])
                # Push the largest neighbour first so the smallest is popped next.
                for nxt in reversed(adj[node]):
                    if nxt != back:
                        came_from[nxt] = node
                        stack.append(nxt)
            orders[start] = order
        answers.append(orders[start][k - 1])
    return answers
