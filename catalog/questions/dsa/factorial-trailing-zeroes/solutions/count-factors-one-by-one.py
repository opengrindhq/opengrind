def trailing_zeroes(n: int) -> int:
    total = 0
    for number in range(1, n + 1):
        while number % 5 == 0:
            total += 1
            number //= 5
    return total
