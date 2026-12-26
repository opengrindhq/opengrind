def fibonacci_series(n: int) -> list[int]:
    # Wrong on purpose: the first number goes in before the loop, so it is returned even when n is 0.
    result = [0]
    a, b = 0, 1
    for _ in range(n - 1):
        result.append(b)
        a, b = b, a + b
    return result
