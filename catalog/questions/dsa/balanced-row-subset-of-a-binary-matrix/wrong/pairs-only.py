def balanced_row_subset(grid):
    masks = []
    for row in grid:
        mask = 0
        for j, bit in enumerate(row):
            if bit:
                mask |= 1 << j
        masks.append(mask)
    for i in range(len(masks)):
        for j in range(i + 1, len(masks)):
            if masks[i] & masks[j] == 0:
                return [i, j]
    return []
