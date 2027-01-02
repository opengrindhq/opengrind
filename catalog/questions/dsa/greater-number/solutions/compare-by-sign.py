def greater_number(a: int, b: int) -> int:
    a_below = a < 0
    b_below = b < 0
    a_size = abs(a)  # how far a is from zero
    b_size = abs(b)
    if a_below and b_below:
        greater = a if a_size <= b_size else b  # both below zero: the nearer one
    elif a_below:
        greater = b
    elif b_below:
        greater = a
    else:
        greater = a if a_size >= b_size else b  # neither below zero: the farther one
    return greater
