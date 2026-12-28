def number_of_subarrays(nums: list[int]) -> int:
    total = 0
    n = len(nums)
    for i in range(n):
        first = nums[i]
        largest = first
        for j in range(i, n):
            last = nums[j]
            largest = max(largest, last)
            counts = first == largest and last == largest
            if counts:
                total += 1
    return total
