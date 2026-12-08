def max_sum_submatrix(matrix: list[list[int]], k: int) -> int:
    rows, cols = len(matrix), len(matrix[0])
    best = None
    for top in range(rows):
        sums = [0] * cols
        for bottom in range(top, rows):
            for c in range(cols):
                sums[c] += matrix[bottom][c]
            # Wrong on purpose: only the largest run of columns is checked against k.
            run = 0
            run_best = None
            for value in sums:
                run = max(run, 0) + value
                if run_best is None or run > run_best:
                    run_best = run
            if run_best <= k and (best is None or run_best > best):
                best = run_best
    return best
