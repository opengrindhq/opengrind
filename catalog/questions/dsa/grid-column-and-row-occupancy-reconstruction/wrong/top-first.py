def reconstruct_occupancy(column_counts: list[int], top: int, bottom: int) -> list[list[int]]:
    # Wrong on purpose: single columns fill the top row first, without keeping houses for later two-house columns.
    n = len(column_counts)
    top_row = [0] * n
    bottom_row = [0] * n
    for i, c in enumerate(column_counts):
        if c == 2:
            top_row[i] = 1
            bottom_row[i] = 1
            top -= 1
            bottom -= 1
        elif c == 1:
            if top > 0:
                top_row[i] = 1
                top -= 1
            else:
                bottom_row[i] = 1
                bottom -= 1
    return [top_row, bottom_row]
