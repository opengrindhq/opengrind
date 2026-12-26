def confusing_number(n: int) -> bool:
    turn = {0: 0, 1: 1, 6: 9, 8: 8, 9: 6}
    turned = 0
    rest = n
    while rest:
        digit = rest % 10
        if digit not in turn:
            return False
        reads = turn[digit]
        # Times ten moves the digits already there one place left, so this one fits on the right.
        turned = turned * 10 + reads
        rest //= 10
    return turned != n
