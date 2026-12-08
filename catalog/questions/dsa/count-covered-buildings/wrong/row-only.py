def count_covered(n: int, xs: list[int], ys: list[int]) -> int:
    # Wrong on purpose: checks only the row, never the column.
    lo = {}
    hi = {}
    for x, y in zip(xs, ys):
        lo[y] = min(lo.get(y, x), x)
        hi[y] = max(hi.get(y, x), x)
    return sum(1 for x, y in zip(xs, ys) if lo[y] < x < hi[y])
