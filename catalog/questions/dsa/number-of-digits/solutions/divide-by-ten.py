def count_digits(x: str) -> int:
    n = int(x)
    count = 0
    while n > 0:
        n //= 10
        count += 1
    return count
