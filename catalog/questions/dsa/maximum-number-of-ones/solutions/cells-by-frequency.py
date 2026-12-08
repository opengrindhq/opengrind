def max_ones_matrix(width: int, height: int, n: int, limit: int) -> int:
    rows_full, rows_base = height % n, height // n
    cols_full, cols_base = width % n, width // n
    classes = [
        ((rows_base + 1) * (cols_base + 1), rows_full * cols_full),
        ((rows_base + 1) * cols_base, rows_full * (n - cols_full)),
        (rows_base * (cols_base + 1), (n - rows_full) * cols_full),
        (rows_base * cols_base, (n - rows_full) * (n - cols_full)),
    ]
    classes.sort(key=lambda c: c[0], reverse=True)
    total = 0
    left = limit
    for freq, count in classes:
        take = min(count, left)
        total += take * freq
        left -= take
    return total
