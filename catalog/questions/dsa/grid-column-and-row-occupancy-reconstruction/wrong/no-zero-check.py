def reconstruct_occupancy(column_counts: list[int], top: int, bottom: int) -> list[list[int]]:
    # Wrong on purpose: compares only the number of houses, and never asks whether each row can hold its share.
    n = len(column_counts)
    if sum(column_counts) != top + bottom:
        return []
    top_row = [0] * n
    bottom_row = [0] * n
    for i in range(n):
        if column_counts[i] == 2:
            top_row[i] = 1
            bottom_row[i] = 1
            top -= 1
            bottom -= 1
    for i in range(n):
        if column_counts[i] == 1:
            if top > 0:
                top_row[i] = 1
                top -= 1
            else:
                bottom_row[i] = 1
                bottom -= 1
    return [top_row, bottom_row]
