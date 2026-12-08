def count_cells(n: int, q: int) -> int:
    # Wrong on purpose: counts from the top-left corner and forgets the cells cut off past row or column n.
    return min(q - 1, n)
