PRIMES = [1_000_000_007, 998_244_353]


def matrix_rank(matrix: list[list[int]]) -> int:
    n, m = len(matrix), len(matrix[0])
    best = 0
    for p in PRIMES:
        rows = [[x % p for x in row] for row in matrix]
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
        # A prime can hide a pivot but never invent one, so the larger count is the one to trust.
        best = max(best, rank)
    return best
