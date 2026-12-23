def critical_connections(n, connections):
    graph = [[] for _ in range(n)]
    for a, b in connections:
        graph[a].append(b)
        graph[b].append(a)
    disc = [-1] * n          # discovery order; -1 means not reached yet
    parent = [-1] * n
    next_index = [0] * n     # next neighbour of each server to look at
    bridges = []
    clock = 0
    disc[0] = clock
    clock += 1
    stack = [0]
    low = disc[:]            # smallest discovery order the subtree can get back to; starts as its own
    while stack:
        u = stack[-1]
        if next_index[u] < len(graph[u]):
            v = graph[u][next_index[u]]
            next_index[u] += 1
            if disc[v] == -1:
                parent[v] = u
                stack.append(v)
                disc[v] = low[v] = clock
                clock += 1
            elif v != parent[u]:
                low[u] = min(low[u], disc[v])
        else:
            # Every neighbour of u is done: judge the link to its parent, then hand its low value up.
            stack.pop()
            p = parent[u]
            if p != -1:
                if low[u] > disc[p]:
                    bridges.append([p, u])
                low[p] = min(low[p], low[u])
    return bridges
