def all_cells_dist_order(rows: int, cols: int, r_center: int, c_center: int) -> list[list[int]]:
    # The largest possible distance is corner to corner: rows - 1 plus cols - 1 steps.
    buckets = [[] for _ in range(rows + cols - 1)]
    for r in range(rows):
        for c in range(cols):
            row_gap = abs(r - r_center)
            col_gap = abs(c - c_center)
            distance = row_gap + col_gap
            buckets[distance].append([r, c])
    answer = []
    for bucket in buckets:
        answer.extend(bucket)
    return answer
