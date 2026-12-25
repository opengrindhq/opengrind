def k_weakest_rows(mat: list[list[int]], k: int) -> list[int]:
    keys = []
    for i, row in enumerate(mat):
        guards = sum(row)
        keys.append((guards, i))  # the guard count first, the row index for ties
    ranked = sorted(keys)
    weakest = [i for guards, i in ranked[:k]]
    return weakest
