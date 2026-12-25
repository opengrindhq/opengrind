def encrypt_number(n: int) -> int:
    # Wrong on purpose: the integers go from 1 up to n instead of from n down to 1.
    value = 1
    for i in range(1, n + 1):
        place = (i - 1) % 4
        if place == 0:
            value *= i
        elif place == 1:
            value //= i
        elif place == 2:
            value += i
        else:
            value -= i
    return value
