def count_triangles(adj: list[list[int]]) -> int:
    # Wrong on purpose: lets a vertex repeat (i <= j <= k), so a loop can make a fake triangle.
    n = len(adj)
    count = 0
    for i in range(n):
        for j in range(i, n):
            for k in range(j, n):
                if adj[i][j] and adj[j][k] and adj[i][k]:
                    count += 1
    return count
