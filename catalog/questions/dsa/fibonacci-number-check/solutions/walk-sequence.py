def is_fibonacci(n: int) -> bool:
    a, b = 0, 1
    while a < n:
        a, b = b, a + b
    return a == n
