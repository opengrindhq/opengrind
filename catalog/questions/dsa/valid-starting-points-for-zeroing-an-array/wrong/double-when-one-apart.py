def count_valid_selections(nums: list[int]) -> int:
    # Wrong on purpose: sides one apart are treated like equal sides, so both directions are counted.
    total = sum(nums)
    count = 0
    left = 0
    for x in nums:
        if x == 0:
            right = total - left
            if abs(left - right) <= 1:
                count += 2
        left += x
    return count
