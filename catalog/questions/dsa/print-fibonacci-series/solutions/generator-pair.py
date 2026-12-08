def fibonacci_series(n: int) -> list[int]:
    def fib():
        a, b = 0, 1
        while True:
            yield a
            a, b = b, a + b
    result = []
    for value in fib():
        if len(result) == n:
            break
        result.append(value)
    return result
