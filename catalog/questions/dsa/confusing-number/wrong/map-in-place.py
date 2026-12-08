def confusing_number(n: int) -> bool:
    flipped = {0: 0, 1: 1, 6: 9, 8: 8, 9: 6}
    turned = 0
    place = 1
    rest = n
    while rest:
        digit = rest % 10
        if digit not in flipped:
            return False
        turned += flipped[digit] * place
        place *= 10
        rest //= 10
    return turned != n
