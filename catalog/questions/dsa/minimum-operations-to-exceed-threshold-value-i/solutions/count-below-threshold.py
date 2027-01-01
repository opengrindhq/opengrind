def min_operations(nums: list[int], k: int) -> int:
    count = 0
    for value in nums:
        if value < k:
            count += 1
    return count
