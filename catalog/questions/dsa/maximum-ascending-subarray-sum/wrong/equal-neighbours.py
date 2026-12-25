def max_ascending_sum(nums: list[int]) -> int:
    # Wrong on purpose: lets equal neighbours continue the same stretch.
    best = current = nums[0]
    for i in range(1, len(nums)):
        before = nums[i - 1]
        value = nums[i]
        current = current + value if value >= before else value
        best = max(best, current)
    return best
