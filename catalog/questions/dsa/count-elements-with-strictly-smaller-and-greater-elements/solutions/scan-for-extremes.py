def count_elements(nums: list[int]) -> int:
    lowest = highest = nums[0]
    for x in nums:
        lowest = min(lowest, x)
        highest = max(highest, x)
    count = 0
    for x in nums:
        if lowest < x < highest:
            count += 1
    return count
