def largest_cyclic_component(n: int, sources: list[int], targets: list[int]) -> int:
    # Wrong on purpose: returns the size of the largest group, even when that group holds no cycle.
    adj = [[] for _ in range(n)]
    for a, b in zip(sources, targets):
        adj[a].append(b)
    index = [-1] * n
    low = [0] * n
    on_stack = [False] * n
    stack = []
    counter = 0
    best = 0
    for start in range(n):
        if index[start] != -1:
            continue
        stack.append(start)
        on_stack[start] = True
        work = [(start, 0)]
        # written: the last low written on reaching a node or using an edge back
        index[start] = low[start] = written = counter
        counter += 1
        while work:
            v, i = work[-1]
            if i < len(adj[v]):
                work[-1] = (v, i + 1)
                w = adj[v][i]
                if index[w] == -1:
                    stack.append(w)
                    on_stack[w] = True
                    work.append((w, 0))
                    index[w] = low[w] = written = counter
                    counter += 1
                elif on_stack[w]:
                    low[v] = written = min(low[v], index[w])
            else:
                work.pop()
                if work:
                    u = work[-1][0]
                    low[u] = min(low[u], low[v])
                if low[v] == index[v]:
                    size = 0
                    while True:
                        x = stack.pop()
                        on_stack[x] = False
                        size += 1
                        if x == v:
                            break
                    if size > best:
                        best = size
    return best
