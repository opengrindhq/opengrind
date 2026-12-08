def k_weakest_rows(mat: list[list[int]], k: int) -> list[int]:
    counts = [sum(row) for row in mat]
    order = sorted(range(len(mat)), key=lambda i: (counts[i], i))
    return order[:k]
