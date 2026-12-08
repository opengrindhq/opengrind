def num_subarrays_with_sum(nums: list[int], goal: int) -> int:
    # Wrong on purpose: counts the stretches whose sum is at most the goal, and never takes away the smaller ones.
    left = 0
    window = 0
    total = 0
    for right, x in enumerate(nums):
        window += x
        while window > goal and left <= right:
            window -= nums[left]
            left += 1
        total += right - left + 1
    return total
