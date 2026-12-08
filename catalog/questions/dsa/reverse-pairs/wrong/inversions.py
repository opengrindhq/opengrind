def reverse_pairs(nums: list[int]) -> int:
    # Wrong on purpose: counts ordinary inversions, forgetting the factor of two.
    return sum(1 for i in range(len(nums)) for j in range(i + 1, len(nums)) if nums[i] > nums[j])
