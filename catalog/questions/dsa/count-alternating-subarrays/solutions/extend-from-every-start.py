def count_alternating_subarrays(nums: list[int]) -> int:
    total = 0
    for start in range(len(nums)):
        end = start
        total += 1
        while end + 1 < len(nums) and nums[end + 1] != nums[end]:
            end += 1
            total += 1
    return total
