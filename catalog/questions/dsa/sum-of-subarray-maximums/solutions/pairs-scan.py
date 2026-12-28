def sum_of_maximums(nums: list[int]) -> int:
    n = len(nums)
    total = 0
    for start in range(n):
        largest = nums[start]
        for end in range(start, n):
            largest = max(largest, nums[end])
            total += largest
    return total
