def count_zeros(n: int) -> int:
    total = 0
    p = 1
    while p <= n:
        high = n // (p * 10)
        cur = (n // p) % 10
        low = n % p
        if high > 0:
            total += (high - 1) * p
            total += (low + 1) if cur == 0 else p
        p *= 10
    return total
