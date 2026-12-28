def smallest_factorial(n: int) -> int:
    m, zeros = 1, 0
    while zeros < n:
        m += 1
        rest = m
        while rest % 5 == 0:  # each 5 inside m makes one more zero
            zeros += 1
            rest //= 5
    return m
