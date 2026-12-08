def row_and_maximum_ones(mat: list[list[int]]) -> list[int]:
    best_index, best_count = 0, sum(mat[0])
    previous = best_count
    for index in range(1, len(mat)):
        count = sum(mat[index])
        if count > previous:
            best_index, best_count = index, count
        previous = count
    return [best_index, best_count]
