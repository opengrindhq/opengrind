def k_weakest_rows(mat: list[list[int]], k: int) -> list[int]:
    counts = []
    for i, row in enumerate(mat):
        # The 1s come first, so the count is the position of the first 0 (or the row length).
        lo, hi = 0, len(row)
        while lo < hi:
            width = hi - lo  # cells not settled yet
            mid = lo + width // 2
            cell = row[mid]
            if cell == 1:
                lo = mid + 1
            else:
                hi = mid
        counts.append(lo)
    order = sorted(range(len(mat)), key=lambda i: (counts[i], i))
    return order[:k]
