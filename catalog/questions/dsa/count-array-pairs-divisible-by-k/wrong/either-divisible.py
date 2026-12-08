def count_pairs(nums: list[int], k: int) -> int:
    # Wrong on purpose: a pair is counted only when one of its two numbers is itself divisible by k.
    n = len(nums)
    divisible = sum(1 for x in nums if x % k == 0)
    return divisible * (divisible - 1) // 2 + divisible * (n - divisible)
