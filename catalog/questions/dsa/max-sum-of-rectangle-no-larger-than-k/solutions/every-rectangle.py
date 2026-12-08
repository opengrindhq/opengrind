def max_sum_submatrix(matrix: list[list[int]], k: int) -> int:
    rows, cols = len(matrix), len(matrix[0])
    best = None
    for top in range(rows):
        for bottom in range(top, rows):
            for left in range(cols):
                for right in range(left, cols):
                    # Add up every cell of this rectangle directly.
                    total = 0
                    for r in range(top, bottom + 1):
                        for c in range(left, right + 1):
                            total += matrix[r][c]
                    if total <= k and (best is None or total > best):
                        best = total
    return best
