def find_celebrity(graph):
    n = len(graph)
    cand = 0
    for i in range(1, n):
        if graph[cand][i] == 1:
            cand = i
    for i in range(n):
        if i != cand and (graph[cand][i] == 1 or graph[i][cand] == 0):
            return -1
    return cand
