def minimum_possible_sum(n: int, target: int) -> int:
    # Wrong on purpose: stops one short of half the target, so an even target's half is never used.
    low = min(n, (target - 1) // 2)
    high = n - low
    total = low * (low + 1) // 2 + high * target + high * (high - 1) // 2
    return total % (10**9 + 7)
