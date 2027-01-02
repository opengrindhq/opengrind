def sum_from(first: int, count: int) -> int:
    # first, first + 1, ...: count copies of first, plus the extras 0, 1, ..., count - 1.
    return count * first + count * (count - 1) // 2


def minimum_possible_sum(n: int, target: int) -> int:
    low = min(n, target // 2)  # how many of 1, 2, 3, ... we take
    high = n - low  # how many of target, target + 1, ... we take
    low_sum = sum_from(1, low)
    high_sum = sum_from(target, high)
    total = low_sum + high_sum
    return total % (10**9 + 7)
