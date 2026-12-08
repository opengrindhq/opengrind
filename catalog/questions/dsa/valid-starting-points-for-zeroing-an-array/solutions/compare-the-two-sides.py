def count_valid_selections(nums: list[int]) -> int:
    total = sum(nums)
    count = 0
    left = 0
    for x in nums:
        if x == 0:
            right = total - left
            if left == right:
                count += 2
            elif abs(left - right) == 1:
                count += 1
        left += x
    return count
