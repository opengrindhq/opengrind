def sum_base(n: int, k: int) -> int:
    total = 0
    for _ in range(len(str(n))):
        digit = n % k
        total += digit
        n //= k
    return total
