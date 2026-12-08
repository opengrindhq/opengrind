def reverse(x: int) -> int:
    # Wrong on purpose: wraps the flipped number into 32 bits instead of returning 0.
    rest = abs(x)
    flipped = 0
    while rest > 0:
        flipped = flipped * 10 + rest % 10
        rest //= 10
    result = -flipped if x < 0 else flipped
    return (result + 2**31) % 2**32 - 2**31
