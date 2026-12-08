def difference_of_sums(n: int, m: int) -> int:
    total = n * (n + 1) // 2
    k = n // m
    divisible = m * k * (k + 1) // 2
    return total - 2 * divisible
