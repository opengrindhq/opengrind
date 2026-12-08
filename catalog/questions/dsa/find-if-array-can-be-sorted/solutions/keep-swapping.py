def can_sort_array(nums: list[int]) -> bool:
    nums = list(nums)
    changed = True
    while changed:
        changed = False
        for i in range(len(nums) - 1):
            if nums[i] > nums[i + 1] and bin(nums[i]).count("1") == bin(nums[i + 1]).count("1"):
                nums[i], nums[i + 1] = nums[i + 1], nums[i]
                changed = True
    return all(nums[i] <= nums[i + 1] for i in range(len(nums) - 1))
