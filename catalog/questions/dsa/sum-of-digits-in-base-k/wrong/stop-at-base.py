def sum_base(n: int, k: int) -> int:
    total = 0
    while n > k:
        total += n % k
        n //= k
    return total + n
