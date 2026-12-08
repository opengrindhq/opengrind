def encrypt_number(n: int) -> int:
    # Wrong on purpose: the operations run from 1 up to n instead of from n down to 1.
    value = 1
    for i in range(1, n + 1):
        step = (i - 1) % 4
        if step == 0:
            value *= i
        elif step == 1:
            value //= i
        elif step == 2:
            value += i
        else:
            value -= i
    return value
