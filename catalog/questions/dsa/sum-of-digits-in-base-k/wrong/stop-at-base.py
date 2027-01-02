def sum_base(n: int, k: int) -> int:
    total = 0
    while n > k:
        digit = n % k
        total += digit
        n //= k
    digit = n
    return total + digit
