def minimum_operations(nums: list[int]) -> int:
    count = 0
    for x in nums:
        remainder = x % 3
        if remainder != 0:
            count += 1
    return count
