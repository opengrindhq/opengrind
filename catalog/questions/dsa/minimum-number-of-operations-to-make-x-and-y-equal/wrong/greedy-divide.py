def minimum_operations_to_make_equal(x: int, y: int) -> int:
    # Wrong on purpose: divide whenever the value divides evenly, even when y is just below it.
    ops = 0
    while x > y:
        divisor = 0
        if x % 11 == 0:
            divisor = 11
        elif x % 5 == 0:
            divisor = 5
        if divisor:
            x //= divisor
        else:
            x -= 1
        ops += 1
    return ops + (y - x)
