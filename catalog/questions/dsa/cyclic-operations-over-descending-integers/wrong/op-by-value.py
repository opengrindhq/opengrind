def encrypt_number(n: int) -> int:
    # Wrong on purpose: the operation is picked from the integer's value instead of its step.
    value = 1
    for i in range(n, 0, -1):
        step = i % 4
        if step == 0:
            value *= i
        elif step == 1:
            value //= i
        elif step == 2:
            value += i
        else:
            value -= i
    return value
