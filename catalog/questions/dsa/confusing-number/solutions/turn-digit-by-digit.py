def confusing_number(n: int) -> bool:
    flipped = {0: 0, 1: 1, 6: 9, 8: 8, 9: 6}
    turned = 0
    rest = n
    while rest:
        digit = rest % 10
        if digit not in flipped:
            return False
        # The last digit of n becomes the first digit of the turned number.
        turned = turned * 10 + flipped[digit]
        rest //= 10
    return turned != n
