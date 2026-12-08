def all_paths_lead_to_destination(n, edges, source, destination):
    graph = [[] for _ in range(n)]
    for a, b in edges:
        graph[a].append(b)
    if graph[destination]:
        return False
    if not graph[source]:
        return source == destination
    # 0: not reached, 1: on the walk being explored, 2: every walk from here ends at the destination.
    state = [0] * n
    state[source] = 1
    stack = [(source, 0)]
    while stack:
        node, i = stack.pop()
        if i == len(graph[node]):
            state[node] = 2
            continue
        stack.append((node, i + 1))
        nxt = graph[node][i]
        if state[nxt] == 1:
            return False
        if state[nxt] == 2:
            continue
        if not graph[nxt] and nxt != destination:
            return False
        state[nxt] = 1
        stack.append((nxt, 0))
    return True
