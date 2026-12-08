def count_covered(n: int, xs: list[int], ys: list[int]) -> int:
    row_lo = [n + 1] * (n + 1)
    row_hi = [0] * (n + 1)
    col_lo = [n + 1] * (n + 1)
    col_hi = [0] * (n + 1)
    for x, y in zip(xs, ys):
        row_lo[y] = min(row_lo[y], x)
        row_hi[y] = max(row_hi[y], x)
        col_lo[x] = min(col_lo[x], y)
        col_hi[x] = max(col_hi[x], y)
    count = 0
    for x, y in zip(xs, ys):
        if row_lo[y] < x < row_hi[y] and col_lo[x] < y < col_hi[x]:
            count += 1
    return count
