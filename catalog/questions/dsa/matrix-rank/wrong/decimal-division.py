def matrix_rank(matrix: list[list[int]]) -> int:
    # Wrong on purpose: decimals round, so an entry that should be exactly zero can come out tiny and get counted.
    rows = [[float(x) for x in row] for row in matrix]
    n, m = len(rows), len(rows[0])
    rank = 0
    for col in range(m):
        if rank == n:
            break
        pivot = max(range(rank, n), key=lambda r: abs(rows[r][col]))
        if rows[pivot][col] == 0:
            continue
        rows[rank], rows[pivot] = rows[pivot], rows[rank]
        for r in range(rank + 1, n):
            f = rows[r][col] / rows[rank][col]
            rows[r] = [a - f * b for a, b in zip(rows[r], rows[rank])]
        rank += 1
    return rank
