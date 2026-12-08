def k_weakest_rows(mat: list[list[int]], k: int) -> list[int]:
    # Wrong on purpose: the search stops one cell early, so a row of all 1s counts one guard short.
    def guards(row: list[int]) -> int:
        lo, hi = 0, len(row) - 1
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
