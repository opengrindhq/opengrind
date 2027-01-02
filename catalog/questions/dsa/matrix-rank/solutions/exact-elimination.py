def matrix_rank(matrix: list[list[int]]) -> int:
    rows = [list(row) for row in matrix]
    n, m = len(rows), len(rows[0])
    rank = 0
    for col in range(m):
        # The first row not used yet with a nonzero entry in this column, or n when there is none.
        pivot = next((r for r in range(rank, n) if rows[r][col]), n)
        if pivot == n:
            continue
        rows[rank], rows[pivot] = rows[pivot], rows[rank]
        top = rows[rank]
        head = top[col]
        rank += 1
        for r in range(rank, n):
            lead = rows[r][col]
            if lead == 0:
                continue
            # Both products hold head * lead in this column, so the entry becomes 0. No fractions are needed.
            rows[r] = [head * a - lead * b for a, b in zip(rows[r], top)]
    return rank
