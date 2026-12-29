def max_covered_rows(matrix: list[list[int]], num_select: int) -> int:
    # Wrong on purpose: keep the columns with the most 1s, without asking which rows they complete.
    rows, cols = len(matrix), len(matrix[0])
    counts = [sum(matrix[i][j] for i in range(rows)) for j in range(cols)]
    order = sorted(range(cols), key=lambda j: (-counts[j], j))
    chosen = set(order[:num_select])
    covered = 0
    for i in range(rows):
        outside = [j for j in range(cols) if matrix[i][j] == 1 and j not in chosen]
        if not outside:
            covered += 1
    return covered
