def reverse(x: int) -> int:
    # Wrong on purpose: checks only the top of the range, so a too-negative answer gets through.
    rest = abs(x)
    flipped = 0
    while rest > 0:
        flipped = flipped * 10 + rest % 10
        rest //= 10
    result = -flipped if x < 0 else flipped
    return 0 if result > 2**31 - 1 else result
