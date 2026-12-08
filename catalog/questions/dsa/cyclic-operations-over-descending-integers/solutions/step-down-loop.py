def encrypt_number(n: int) -> int:
    value = 1
    for i in range(n, 0, -1):
        step = (n - i) % 4
        if step == 0:
            value *= i
        elif step == 1:
            value //= i
        elif step == 2:
            value += i
        else:
            value -= i
    return value
