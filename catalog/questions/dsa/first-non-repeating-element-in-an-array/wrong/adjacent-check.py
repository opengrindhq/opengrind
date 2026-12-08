def first_unique(nums: list[int]) -> int:
    # Wrong on purpose: only the neighbours are checked, so a far-away repeat goes unnoticed.
    n = len(nums)
    for i in range(n):
        left = nums[i - 1] if i > 0 else None
        right = nums[i + 1] if i + 1 < n else None
        if nums[i] != left and nums[i] != right:
            return nums[i]
    return -1
