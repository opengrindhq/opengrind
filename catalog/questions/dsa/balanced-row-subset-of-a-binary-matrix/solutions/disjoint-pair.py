def balanced_row_subset(grid):
    first_row_with = {}
    for i, row in enumerate(grid):
        mask = 0
        for j, bit in enumerate(row):
            if bit:
                mask |= 1 << j
        if mask == 0:
            return [i]
        first_row_with.setdefault(mask, i)
    masks = list(first_row_with)
    for a in masks:
        for b in masks:
            if a < b and a & b == 0:
                return sorted([first_row_with[a], first_row_with[b]])
    return []
