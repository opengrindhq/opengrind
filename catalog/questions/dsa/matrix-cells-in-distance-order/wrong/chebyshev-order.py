def all_cells_dist_order(rows, cols, r_center, c_center):
    # Wrong on purpose: distance is the larger of the row gap and the column gap, not their sum.
    cells = []
    for r in range(rows):
        for c in range(cols):
            larger_gap = max(abs(r - r_center), abs(c - c_center))
            cells.append((larger_gap, r, c))
    cells.sort()
    answer = []
    for larger_gap, r, c in cells:
        answer.append([r, c])
    return answer
