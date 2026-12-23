def find_celebrity(graph):
    n = len(graph)
    cand = 0
    for i in range(1, n):
        knows = graph[cand][i]
        if knows == 1:
            cand = i  # the old candidate knows someone, so it is out
        # otherwise the candidate does not know i, so i is out
    for i in range(n):
        if i == cand:
            continue
        knows = graph[cand][i]  # must be 0
        known = graph[i][cand]  # must be 1
        if knows == 1 or known == 0:
            return -1
    return cand
