def count_distributions(n: int) -> int:
    if n < 3:
        return 0
    total = (n - 1) * (n - 2) // 2
    low = n // 3 + 1
    high = (n - 1) // 2
    ties = max(0, high - low + 1)
    all_equal = 1 if n % 3 == 0 else 0
    return total - 3 * ties - all_equal
