# Wrong on purpose: the last candidate is returned without being checked.
def find_celebrity(graph):
    n = len(graph)
    cand = 0
    for i in range(1, n):
        if graph[cand][i] == 1:
            cand = i
    return cand
