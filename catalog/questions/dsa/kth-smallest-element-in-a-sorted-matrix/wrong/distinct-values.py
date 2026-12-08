def kth_smallest(matrix: list[list[int]], k: int) -> int:
    # Wrong on purpose: counts each distinct value once, as if repeats took no place in the order.
    values = sorted({v for row in matrix for v in row})
    return values[k - 1]
