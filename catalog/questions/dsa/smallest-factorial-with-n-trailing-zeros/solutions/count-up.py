def smallest_factorial(n: int) -> int:
    m, zeros = 1, 0
    while zeros < n:
        m += 1
        x = m
        while x % 5 == 0:
            zeros += 1
            x //= 5
    return m
