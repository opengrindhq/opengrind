def arrange_coins(n: int) -> int:
    rows, row_size, placed = 0, 1, 0
    for _ in range(n):
        placed += 1
        if placed == row_size:  # the row is full: count it and start one a coin longer
            rows += 1
            row_size += 1
            placed = 0
    return rows
