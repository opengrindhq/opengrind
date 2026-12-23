def find_celebrity(graph):
    n = len(graph)
    for c in range(n):
        passes = True
        for i in range(n):
            if i == c:
                continue
            knows = graph[c][i]  # a celebrity knows nobody else
            known = graph[i][c]  # everyone else knows a celebrity
            if knows == 1 or known == 0:
                passes = False
                break
        if passes:
            return c
    return -1
