def row_and_maximum_ones(mat: list[list[int]]) -> list[int]:
    best_index, best_count = 0, -1
    for index, row in enumerate(mat):
        count = sum(row)
        if count >= best_count:
            best_index, best_count = index, count
    return [best_index, best_count]
