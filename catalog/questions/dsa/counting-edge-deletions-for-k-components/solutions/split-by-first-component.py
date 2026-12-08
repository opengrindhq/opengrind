def count_edge_deletions(n: int, k: int, m: int) -> int:
    binom = [[0] * (n + 1) for _ in range(n + 1)]
    for i in range(n + 1):
        binom[i][0] = 1 % m
        for j in range(1, i + 1):
            binom[i][j] = (binom[i - 1][j - 1] + binom[i - 1][j]) % m
    # graphs[s]: all graphs on s vertices, connected or not
    graphs = [pow(2, s * (s - 1) // 2, m) for s in range(n + 1)]
    # conn[s]: connected graphs on s vertices
    conn = [0] * (n + 1)
    for s in range(1, n + 1):
        total = graphs[s]
        for t in range(1, s):
            total -= binom[s - 1][t - 1] * conn[t] % m * graphs[s - t]
        conn[s] = total % m
    # ways[size][c]: graphs on size vertices with exactly c components
    ways = [[0] * (k + 1) for _ in range(n + 1)]
    ways[0][0] = 1 % m
    for size in range(1, n + 1):
        for comps in range(1, min(k, size) + 1):
            total = 0
            for s in range(1, size + 1):
                total += binom[size - 1][s - 1] * conn[s] % m * ways[size - s][comps - 1]
            ways[size][comps] = total % m
    answer = ways[n][k]
    if k == 1:
        answer = (answer - 1) % m
    return answer
