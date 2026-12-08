def minimum_possible_sum(n: int, target: int) -> int:
    low = min(n, target // 2)
    high = n - low
    total = low * (low + 1) // 2 + high * target + high * (high - 1) // 2
    return total % (10**9 + 7)
