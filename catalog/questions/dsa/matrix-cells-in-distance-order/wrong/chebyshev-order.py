def all_cells_dist_order(rows, cols, r_center, c_center):
    # Wrong on purpose: distance is the larger of the row gap and the column gap, not their sum.
    cells = [[r, c] for r in range(rows) for c in range(cols)]
    cells.sort(key=lambda cell: max(abs(cell[0] - r_center), abs(cell[1] - c_center)))
    return cells
