def k_weakest_rows(mat: list[list[int]], k: int) -> list[int]:
    # Wrong on purpose: equal counts put the higher row index first.
    counts = [sum(row) for row in mat]
    order = sorted(range(len(mat)), key=lambda i: (counts[i], -i))
    return order[:k]
