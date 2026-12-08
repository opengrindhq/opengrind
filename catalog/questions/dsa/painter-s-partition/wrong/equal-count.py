def min_paint_time(painters: int, boards: list[int], unit_time: int) -> int:
    # Wrong on purpose: gives every painter the same number of boards, ignoring their lengths.
    n = len(boards)
    k = min(painters, n)
    base, extra = divmod(n, k)
    best = 0
    start = 0
    for i in range(k):
        size = base + (1 if i < extra else 0)
        best = max(best, sum(boards[start:start + size]))
        start += size
    return best * unit_time % 10000003
