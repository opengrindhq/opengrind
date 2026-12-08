from math import gcd


def min_operations(nums: list[int], nums_divide: list[int]) -> int:
    # A value divides every number in nums_divide exactly when it divides their greatest common divisor.
    divisor = 0
    for value in nums_divide:
        divisor = gcd(divisor, value)
    deleted = 0
    for value in sorted(nums):
        if divisor % value == 0:
            return deleted
        deleted += 1
    return -1
