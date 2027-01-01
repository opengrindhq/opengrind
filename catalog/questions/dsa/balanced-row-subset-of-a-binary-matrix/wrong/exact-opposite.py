def balanced_row_subset(grid):
    full = (1 << len(grid[0])) - 1
    first_row = {}
    for i, row in enumerate(grid):
        mask = 0
        for j, bit in enumerate(row):
            if bit:
                mask |= 1 << j
        if mask == 0:
            return [i]
        if full ^ mask in first_row:
            return [first_row[full ^ mask], i]
        if mask not in first_row:
            first_row[mask] = i
    return []
