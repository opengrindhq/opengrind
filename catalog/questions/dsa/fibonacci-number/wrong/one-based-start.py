def fib(n: int) -> int:
    # Wrong on purpose: treats both base cases as one, so position zero gives 1.
    if n < 2:
        return 1
    a, b = 1, 1
    for _ in range(n - 2):
        a, b = b, a + b
    return b
