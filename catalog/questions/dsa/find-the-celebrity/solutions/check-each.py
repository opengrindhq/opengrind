def find_celebrity(graph):
    n = len(graph)
    for c in range(n):
        if all(graph[i][c] == 1 for i in range(n) if i != c) and all(graph[c][j] == 0 for j in range(n) if j != c):
            return c
    return -1
