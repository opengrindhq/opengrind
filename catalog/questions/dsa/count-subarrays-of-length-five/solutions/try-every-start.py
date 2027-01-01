def count_subarrays(nums: list[int]) -> int:
    count = 0
    for start in range(len(nums)):
        end = start + 4
        if end < len(nums):
            count += 1
    return count
