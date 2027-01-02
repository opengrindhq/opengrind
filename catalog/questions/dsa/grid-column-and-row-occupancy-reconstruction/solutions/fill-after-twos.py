def reconstruct_occupancy(column_counts: list[int], top: int, bottom: int) -> list[list[int]]:
    n = len(column_counts)
    top_row = [0] * n
    bottom_row = [0] * n
    singles = []
    for i in range(n):
        if column_counts[i] == 2:
            top_row[i] = 1
            bottom_row[i] = 1
            top -= 1
            bottom -= 1
        elif column_counts[i] == 1:
            singles.append(i)
    if top < 0 or bottom < 0 or top + bottom != len(singles):
        return []
    for k in range(len(singles)):
        if k < top:
            top_row[singles[k]] = 1
        else:
            bottom_row[singles[k]] = 1
    return [top_row, bottom_row]
