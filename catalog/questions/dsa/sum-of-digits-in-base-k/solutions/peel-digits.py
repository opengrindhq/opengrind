def sum_base(n: int, k: int) -> int:
    total = 0
    while n > 0:
        digit = n % k
        total += digit
        n //= k
    return total
