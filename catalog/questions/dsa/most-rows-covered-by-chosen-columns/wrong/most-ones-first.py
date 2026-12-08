def max_covered_rows(matrix: list[list[int]], num_select: int) -> int:
    # Wrong on purpose: keep the columns with the most 1s, without asking which rows they complete.
    rows, cols = len(matrix), len(matrix[0])
    counts = [sum(matrix[i][j] for i in range(rows)) for j in range(cols)]
    order = sorted(range(cols), key=lambda j: (-counts[j], j))
    chosen = set(order[:num_select])
    return sum(1 for row in matrix if all(row[j] == 0 or j in chosen for j in range(cols)))
