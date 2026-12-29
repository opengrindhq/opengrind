from math import gcd


def min_operations(nums: list[int], nums_divide: list[int]) -> int:
    # A value divides every number in nums_divide exactly when it divides their greatest common divisor.
    divisor = 0
    for target in nums_divide:
        divisor = gcd(divisor, target)
    ordered = sorted(nums)
    deleted = 0
    for value in ordered:
        left = divisor % value
        if left == 0:
            return deleted
        deleted += 1
    return -1
