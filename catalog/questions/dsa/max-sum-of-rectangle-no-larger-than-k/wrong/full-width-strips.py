def max_sum_submatrix(matrix: list[list[int]], k: int) -> int:
    # Wrong on purpose: only rectangles that span every column are considered.
    rows = len(matrix)
    best = None
    for top in range(rows):
        for bottom in range(top, rows):
            total = sum(sum(matrix[r]) for r in range(top, bottom + 1))
            if total <= k and (best is None or total > best):
                best = total
    return best
