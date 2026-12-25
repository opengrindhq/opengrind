def encrypt_number(n: int) -> int:
    # Wrong on purpose: the place comes from the integer itself, not from the steps done.
    value = 1
    for i in range(n, 0, -1):
        place = i % 4
        if place == 0:
            value *= i
        elif place == 1:
            value //= i
        elif place == 2:
            value += i
        else:
            value -= i
    return value
