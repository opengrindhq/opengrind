def connected_counts(n: int, m: int, binom: list[list[int]], graphs: list[int]) -> list[int]:
    # conn[size]: connected graphs on size vertices
    conn = [0] * (n + 1)
    for size in range(1, n + 1):
        left = graphs[size]
        # take away the graphs where vertex 1's piece misses someone
        for piece in range(1, size):
            others = size - piece
            choose = binom[size - 1][piece - 1]
            split = choose * conn[piece] % m * graphs[others] % m
            left = (left - split) % m
        conn[size] = left
    return conn


def count_edge_deletions(n: int, k: int, m: int) -> int:
    binom = [[0] * (n + 1) for _ in range(n + 1)]
    for i in range(n + 1):
        binom[i][0] = 1 % m
        for j in range(1, i + 1):
            binom[i][j] = (binom[i - 1][j - 1] + binom[i - 1][j]) % m
    # graphs[size]: all graphs on size vertices, connected or not
    graphs = [pow(2, size * (size - 1) // 2, m) for size in range(n + 1)]
    conn = connected_counts(n, m, binom, graphs)
    # ways[size][pieces]: graphs on size vertices in exactly that many pieces
    ways = [[0] * (k + 1) for _ in range(n + 1)]
    ways[0][0] = 1 % m
    for size in range(1, n + 1):
        for pieces in range(1, min(k, size) + 1):
            # splits: one count for each size of vertex 1's piece
            splits = []
            for piece in range(1, size + 1):
                others = size - piece
                choose = binom[size - 1][piece - 1]
                splits.append(choose * conn[piece] % m * ways[others][pieces - 1] % m)
            ways[size][pieces] = sum(splits) % m
    answer = ways[n][k]
    if k == 1:
        answer = (answer - 1) % m
    return answer
