def single_number(nums: list[int]) -> int:
    # Wrong on purpose: assumes equal values sit side by side, and checks the list in pairs.
    for i in range(0, len(nums) - 1, 2):
        if nums[i] != nums[i + 1]:
            return nums[i]
    return nums[-1]
