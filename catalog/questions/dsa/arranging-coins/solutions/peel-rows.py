def arrange_coins(n: int) -> int:
    rows = 0
    while n >= rows + 1:  # enough coins are left for the next row
        rows += 1
        n -= rows
    return rows
