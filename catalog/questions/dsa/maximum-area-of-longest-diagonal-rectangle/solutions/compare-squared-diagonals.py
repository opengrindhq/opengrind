def area_of_max_diagonal(dimensions: list[list[int]]) -> int:
    best_diagonal, best_area = -1, 0
    for length, width in dimensions:
        diagonal = length * length + width * width
        area = length * width
        if diagonal > best_diagonal or (diagonal == best_diagonal and area > best_area):
            best_diagonal, best_area = diagonal, area
    return best_area
