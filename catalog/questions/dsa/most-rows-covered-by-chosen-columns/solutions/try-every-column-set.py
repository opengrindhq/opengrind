def max_covered_rows(matrix: list[list[int]], num_select: int) -> int:
    cols = len(matrix[0])
    row_masks = []
    for row in matrix:
        mask = 0
        for j, cell in enumerate(row):
            if cell == 1:
                mask |= 1 << j
        row_masks.append(mask)
    best = 0
    for chosen in range(1 << cols):
        if bin(chosen).count("1") != num_select:
            continue
        covered = sum(1 for mask in row_masks if (mask & ~chosen) == 0)
        best = max(best, covered)
    return best
