def area_of_max_diagonal(dimensions: list[list[int]]) -> int:
    # Wrong on purpose: keeps the first rectangle with the longest diagonal and never looks at area on a tie.
    best_square_sum, best_area = -1, 0
    for length, width in dimensions:
        square_sum = length * length + width * width
        if square_sum > best_square_sum:
            best_square_sum, best_area = square_sum, length * width
    return best_area
