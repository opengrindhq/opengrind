def count_pairs(nums, low, high):
    n = len(nums)
    count = 0
    for i in range(n - 1):
        for j in range(i + 1, n):
            value = nums[i] ^ nums[j]
            if low <= value <= high:
                count += 1
    return count
