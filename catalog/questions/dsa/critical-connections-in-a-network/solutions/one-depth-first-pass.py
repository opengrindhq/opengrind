def critical_connections(n, connections):
    graph = [[] for _ in range(n)]
    for a, b in connections:
        graph[a].append(b)
        graph[b].append(a)
    disc = [-1] * n          # discovery order; -1 means not reached yet
    low = [0] * n            # smallest discovery order reachable from the subtree
    parent = [-1] * n
    next_index = [0] * n     # next neighbour of each server to look at
    bridges = []
    clock = 0
    disc[0] = low[0] = clock
    clock += 1
    stack = [0]
    while stack:
        u = stack[-1]
        if next_index[u] < len(graph[u]):
            v = graph[u][next_index[u]]
            next_index[u] += 1
            if disc[v] == -1:
                parent[v] = u
                disc[v] = low[v] = clock
                clock += 1
                stack.append(v)
            elif v != parent[u]:
                low[u] = min(low[u], disc[v])
        else:
            # Every neighbour of u is done: hand its low value up to the parent.
            stack.pop()
            p = parent[u]
            if p != -1:
                low[p] = min(low[p], low[u])
                if low[u] > disc[p]:
                    bridges.append([p, u])
    return bridges
