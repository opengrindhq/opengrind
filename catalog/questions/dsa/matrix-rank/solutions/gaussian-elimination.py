P1 = 1_000_000_007
P2 = 998_244_353


def rank_mod(matrix: list[list[int]], p: int) -> int:
    rows = [[x % p for x in row] for row in matrix]
    n, m = len(rows), len(rows[0])
    rank = 0
    for col in range(m):
        if rank == n:
            break
        pivot = next((r for r in range(rank, n) if rows[r][col]), None)
        if pivot is None:
            continue
        rows[rank], rows[pivot] = rows[pivot], rows[rank]
        pivot_row = rows[rank]
        inv = pow(pivot_row[col], p - 2, p)
        for r in range(rank + 1, n):
            row = rows[r]
            if row[col]:
                f = row[col] * inv % p
                row[col:] = [(a - f * b) % p for a, b in zip(row[col:], pivot_row[col:])]
        rank += 1
    return rank


def matrix_rank(matrix: list[list[int]]) -> int:
    return max(rank_mod(matrix, P1), rank_mod(matrix, P2))
