def reconstruct_occupancy(column_counts: list[int], top: int, bottom: int) -> list[list[int]]:
    n = len(column_counts)
    top_row = [0] * n
    bottom_row = [0] * n
    singles = []
    for i, c in enumerate(column_counts):
        if c == 2:
            top_row[i] = 1
            bottom_row[i] = 1
            top -= 1
            bottom -= 1
        elif c == 1:
            singles.append(i)
    if top < 0 or bottom < 0 or top + bottom != len(singles):
        return []
    for i in singles[:top]:
        top_row[i] = 1
    for i in singles[top:]:
        bottom_row[i] = 1
    return [top_row, bottom_row]
