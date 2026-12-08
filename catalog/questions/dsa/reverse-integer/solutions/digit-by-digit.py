def reverse(x: int) -> int:
    limit = 2**31
    rest = abs(x)
    flipped = 0
    while rest > 0:
        flipped = flipped * 10 + rest % 10
        rest //= 10
    result = -flipped if x < 0 else flipped
    return result if -limit <= result < limit else 0
