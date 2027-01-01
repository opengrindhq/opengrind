def balanced_row_subset(grid):
    first_row = {}
    for i, row in enumerate(grid):
        mask = 0
        for j, bit in enumerate(row):
            if bit:
                mask |= 1 << j
        if mask == 0:
            return [i]
        if mask not in first_row:
            first_row[mask] = i
    masks = list(first_row)
    for x in range(len(masks)):
        for y in range(x + 1, len(masks)):
            upper = first_row[masks[x]]
            lower = first_row[masks[y]]
            shared = masks[x] & masks[y]
            if shared == 0:
                return [upper, lower]
    return []
