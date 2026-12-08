def all_cells_dist_order(rows, cols, r_center, c_center):
    # The largest distance is the far corner: rows - 1 plus cols - 1 steps.
    buckets = [[] for _ in range(rows + cols - 1)]
    for r in range(rows):
        for c in range(cols):
            buckets[abs(r - r_center) + abs(c - c_center)].append([r, c])
    answer = []
    for bucket in buckets:
        answer.extend(bucket)
    return answer
