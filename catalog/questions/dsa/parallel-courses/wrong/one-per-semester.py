def minimum_semesters(n, relations):
    # Wrong on purpose: finds an order that respects the prerequisites, then counts one course per semester.
    graph = [[] for _ in range(n + 1)]
    indegree = [0] * (n + 1)
    for a, b in relations:
        graph[a].append(b)
        indegree[b] += 1
    ready = [c for c in range(1, n + 1) if indegree[c] == 0]
    taken = 0
    while ready:
        c = ready.pop()
        taken += 1
        for d in graph[c]:
            indegree[d] -= 1
            if indegree[d] == 0:
                ready.append(d)
    return taken if taken == n else -1
