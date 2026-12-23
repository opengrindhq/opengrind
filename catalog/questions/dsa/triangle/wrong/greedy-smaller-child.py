def minimum_total(triangle: list[list[int]]) -> int:
    # Wrong on purpose: from each number, step to whichever number below is smaller.
    total, col = 0, 0
    for r, row in enumerate(triangle):
        number = row[col]
        total += number
        if r + 1 < len(triangle):
            below = triangle[r + 1][col]
            right = triangle[r + 1][col + 1]
            if below > right:
                col += 1
    return total
