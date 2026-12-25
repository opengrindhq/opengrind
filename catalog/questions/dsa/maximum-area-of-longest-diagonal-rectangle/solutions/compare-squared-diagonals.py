def area_of_max_diagonal(dimensions: list[list[int]]) -> int:
    best_square_sum, best_area = -1, 0
    for length, width in dimensions:
        square_sum = length * length + width * width
        area = length * width
        if square_sum > best_square_sum or (square_sum == best_square_sum and area > best_area):
            best_square_sum, best_area = square_sum, area
    return best_area
