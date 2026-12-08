def arrange_coins(n: int) -> int:
    # Wrong on purpose: rounds the square root of twice the coins down, with no check on the rows.
    return int((2 * n) ** 0.5)
