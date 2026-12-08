def area_of_max_diagonal(dimensions: list[list[int]]) -> int:
    # Wrong on purpose: keeps the first rectangle with the longest diagonal and never looks at area on a tie.
    best_diagonal, best_area = -1, 0
    for length, width in dimensions:
        diagonal = length * length + width * width
        if diagonal > best_diagonal:
            best_diagonal, best_area = diagonal, length * width
    return best_area
