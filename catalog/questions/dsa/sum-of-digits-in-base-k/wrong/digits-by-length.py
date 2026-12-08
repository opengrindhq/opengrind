def sum_base(n: int, k: int) -> int:
    total = 0
    for _ in range(len(str(n))):
        total += n % k
        n //= k
    return total
