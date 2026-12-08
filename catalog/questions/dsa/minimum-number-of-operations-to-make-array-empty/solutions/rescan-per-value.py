def min_operations(nums: list[int]) -> int:
    total = 0
    for value in set(nums):
        count = nums.count(value)
        if count == 1:
            return -1
        total += (count + 2) // 3
    return total
