def min_alternating_diff(nums: list[int]) -> int:
    diff = 0
    for i, x in enumerate(nums):
        diff += x if i % 2 == 1 else -x
    return min(diff, -diff)
