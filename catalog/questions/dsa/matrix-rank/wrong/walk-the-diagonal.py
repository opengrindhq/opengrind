def matrix_rank(matrix: list[list[int]]) -> int:
    # Wrong on purpose: column c may only use row c or a lower one, even when an earlier column used no row.
    rows = [list(row) for row in matrix]
    n, m = len(rows), len(rows[0])
    rank = 0
    for c in range(min(n, m)):
        pivot = next((r for r in range(c, n) if rows[r][c]), None)
        if pivot is None:
            continue
        rows[c], rows[pivot] = rows[pivot], rows[c]
        rank += 1
        for r in range(c + 1, n):
            head, lead = rows[c][c], rows[r][c]
            if lead:
                rows[r] = [head * a - lead * b for a, b in zip(rows[r], rows[c])]
    return rank
