def encrypt_number(n: int) -> int:
    # Wrong on purpose: the place never goes back to 0 after subtract, so every step after the fourth subtracts.
    value = 1
    for i in range(n, 0, -1):
        place = n - i
        if place == 0:
            value *= i
        elif place == 1:
            value //= i
        elif place == 2:
            value += i
        else:
            value -= i
    return value
