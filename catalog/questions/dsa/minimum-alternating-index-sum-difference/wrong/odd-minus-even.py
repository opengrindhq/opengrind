def min_alternating_diff(nums: list[int]) -> int:
    # Wrong on purpose: returns the odd minus even difference without taking the smaller of the two results.
    diff = 0
    for i, x in enumerate(nums):
        diff += x if i % 2 == 1 else -x
    return diff
