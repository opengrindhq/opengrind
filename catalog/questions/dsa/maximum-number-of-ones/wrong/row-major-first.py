def max_ones_matrix(width: int, height: int, n: int, limit: int) -> int:
    # Wrong on purpose: take the first limit positions in reading order, ignoring how often each repeats.
    rows_full, rows_base = height % n, height // n
    cols_full, cols_base = width % n, width // n

    def freq(a, b):
        rows = rows_base + (1 if a < rows_full else 0)
        cols = cols_base + (1 if b < cols_full else 0)
        return rows * cols

    total = 0
    picked = 0
    for a in range(n):
        for b in range(n):
            if picked < limit:
                total += freq(a, b)
                picked += 1
    return total
