def clumsy(n: int) -> int:
    total = 0
    current = n
    sign = 1
    for step in range(n - 1):
        k = n - 1 - step
        op = step % 4
        if op == 0:
            current *= k
        elif op == 1:
            current //= k
        elif op == 2:
            total += sign * current
            current, sign = k, 1
        else:
            total += sign * current
            current, sign = k, -1
    return total + sign * current
