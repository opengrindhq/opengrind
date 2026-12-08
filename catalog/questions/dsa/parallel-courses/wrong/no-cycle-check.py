def minimum_semesters(n, relations):
    # Wrong on purpose: counts semesters while courses become ready, and never checks that all were taken.
    graph = [[] for _ in range(n + 1)]
    indegree = [0] * (n + 1)
    for a, b in relations:
        graph[a].append(b)
        indegree[b] += 1
    ready = [c for c in range(1, n + 1) if indegree[c] == 0]
    semesters = 0
    while ready:
        semesters += 1
        next_ready = []
        for c in ready:
            for d in graph[c]:
                indegree[d] -= 1
                if indegree[d] == 0:
                    next_ready.append(d)
        ready = next_ready
    return semesters
