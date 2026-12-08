def minimum_total(triangle: list[list[int]]) -> int:
    # Wrong on purpose: from each number, step to whichever number below is smaller.
    total, col = 0, 0
    for r, row in enumerate(triangle):
        total += row[col]
        if r + 1 < len(triangle):
            below = triangle[r + 1]
            if below[col] > below[col + 1]:
                col += 1
    return total
