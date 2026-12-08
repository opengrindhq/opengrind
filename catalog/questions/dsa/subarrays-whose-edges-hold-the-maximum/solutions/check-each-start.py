def number_of_subarrays(nums: list[int]) -> int:
    total = 0
    n = len(nums)
    for i in range(n):
        largest = nums[i]
        for j in range(i, n):
            largest = max(largest, nums[j])
            if nums[i] == largest and nums[j] == largest:
                total += 1
    return total
