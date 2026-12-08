def xor_up_to(n: int) -> int:
    # Wrong on purpose: the multiples of 4 are treated like the remainder-3 case.
    r = n % 4
    if r == 1:
        return 1
    if r == 2:
        return n + 1
    return 0
