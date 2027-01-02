def reconstruct_occupancy(column_counts: list[int], top: int, bottom: int) -> list[list[int]]:
    n = len(column_counts)
    top_row = [0] * n
    bottom_row = [0] * n
    for i in range(n):
        if column_counts[i] == 2:
            top_row[i] = 1
            bottom_row[i] = 1
            top -= 1
            bottom -= 1
        elif column_counts[i] == 1:
            # Every later column with two houses needs one house from the top row.
            twos_ahead = 0
            for j in range(i + 1, n):
                if column_counts[j] == 2:
                    twos_ahead += 1
            if top > twos_ahead:
                top_row[i] = 1
                top -= 1
            else:
                bottom_row[i] = 1
                bottom -= 1
    if top != 0 or bottom != 0:
        return []
    return [top_row, bottom_row]
