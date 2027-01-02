def sum_from(first: int, count: int) -> int:
    return count * first + count * (count - 1) // 2


def minimum_possible_sum(n: int, target: int) -> int:
    # Wrong on purpose: stops one short of half the target, so an even target's half is never used.
    low = min(n, (target - 1) // 2)
    high = n - low
    low_sum = sum_from(1, low)
    high_sum = sum_from(target, high)
    total = low_sum + high_sum
    return total % (10**9 + 7)
