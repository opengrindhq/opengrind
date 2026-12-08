from math import gcd


def merge_neighbours(nums: list[int]) -> list[int]:
    # Wrong on purpose: merge each number only with the value just before it, and never look back.
    result = []
    for value in nums:
        if result and gcd(result[-1], value) > 1:
            result[-1] = result[-1] // gcd(result[-1], value) * value
        else:
            result.append(value)
    return result
