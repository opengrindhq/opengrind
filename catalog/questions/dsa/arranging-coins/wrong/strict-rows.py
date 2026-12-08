def arrange_coins(n: int) -> int:
    # Wrong on purpose: a row that uses up every remaining coin is never counted.
    rows = 0
    while n > rows + 1:
        rows += 1
        n -= rows
    return rows
