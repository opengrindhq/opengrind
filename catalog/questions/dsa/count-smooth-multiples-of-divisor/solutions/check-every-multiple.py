def count_smooth_multiples(n: int, d: int) -> int:
    total = 0
    for multiple in range(d, n + 1, d):
        rest = multiple
        for p in (2, 3, 5):
            while rest % p == 0:
                rest //= p
        if rest == 1:
            total += 1
    return total
