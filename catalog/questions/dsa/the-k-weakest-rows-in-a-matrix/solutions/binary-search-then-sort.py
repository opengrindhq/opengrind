def k_weakest_rows(mat: list[list[int]], k: int) -> list[int]:
    def guards(row: list[int]) -> int:
        # The 1s come first, so the count is the position of the first 0 (or the row length).
        lo, hi = 0, len(row)
        while lo < hi:
            mid = (lo + hi) // 2
            if row[mid] == 1:
                lo = mid + 1
            else:
                hi = mid
        return lo

    counts = [guards(row) for row in mat]
    order = sorted(range(len(mat)), key=lambda i: (counts[i], i))
    return order[:k]
