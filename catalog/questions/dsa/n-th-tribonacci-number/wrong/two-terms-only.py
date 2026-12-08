def tribonacci(n: int) -> int:
    # Wrong on purpose: adds only the two terms before, as the Fibonacci numbers do.
    a, b = 0, 1
    for _ in range(n):
        a, b = b, a + b
    return a
