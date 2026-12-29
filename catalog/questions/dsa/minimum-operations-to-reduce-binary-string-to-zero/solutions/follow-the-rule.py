def min_operations(s: str) -> int:
    value = int(s, 2)
    x = value
    steps = 0
    while x != 0:
        last_digit = x % 2  # 0 when x is even, 1 when it is odd
        if last_digit == 1:
            x -= 1
        else:
            x //= 2
        steps += 1
        digits = bin(x)[2:]  # x in binary, so you can watch each step change it
    return steps
