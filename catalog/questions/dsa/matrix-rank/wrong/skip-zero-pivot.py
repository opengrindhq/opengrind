P = 1_000_000_007


def matrix_rank(matrix: list[list[int]]) -> int:
    # Wrong on purpose: a column is skipped when the current row is zero there, without looking at lower rows.
    rows = [[x % P for x in row] for row in matrix]
    n, m = len(rows), len(rows[0])
    rank = 0
    for col in range(m):
        if rank == n:
            break
        if rows[rank][col] == 0:
            continue
        pivot_row = rows[rank]
        inv = pow(pivot_row[col], P - 2, P)
        for r in range(rank + 1, n):
            row = rows[r]
            if row[col]:
                f = row[col] * inv % P
                row[col:] = [(a - f * b) % P for a, b in zip(row[col:], pivot_row[col:])]
        rank += 1
    return rank
