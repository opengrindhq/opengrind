def count_triangles(adj: list[list[int]]) -> int:
    n = len(adj)
    count = 0
    for i in range(n):
        for j in range(i + 1, n):
            if not adj[i][j]:
                continue
            for k in range(j + 1, n):
                if adj[j][k] and adj[i][k]:
                    count += 1
    return count
