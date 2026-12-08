def clumsy(n: int) -> int:
    # Wrong on purpose: applies the four operators strictly left to right, ignoring precedence.
    value = n
    for step in range(n - 1):
        k = n - 1 - step
        op = step % 4
        if op == 0:
            value *= k
        elif op == 1:
            value //= k
        elif op == 2:
            value += k
        else:
            value -= k
    return value
