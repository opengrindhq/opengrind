def area_of_max_diagonal(dimensions: list[list[int]]) -> int:
    # Wrong on purpose: returns the largest area, ignoring the diagonals.
    return max(length * width for length, width in dimensions)
