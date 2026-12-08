def encrypt_number(n: int) -> int:
    # Wrong on purpose: the operation counter never wraps back to zero, so every step after the fourth is subtract.
    value = 1
    for i in range(n, 0, -1):
        step = n - i
        if step == 0:
            value *= i
        elif step == 1:
            value //= i
        elif step == 2:
            value += i
        else:
            value -= i
    return value
