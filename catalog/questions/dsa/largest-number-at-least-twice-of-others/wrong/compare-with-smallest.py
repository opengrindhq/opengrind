def dominant_index(nums: list[int]) -> int:
    # Wrong on purpose: compares the largest with the smallest number instead of the biggest of the others.
    largest_index = max(range(len(nums)), key=lambda i: nums[i])
    smallest = min(nums)
    return largest_index if nums[largest_index] >= 2 * smallest else -1
