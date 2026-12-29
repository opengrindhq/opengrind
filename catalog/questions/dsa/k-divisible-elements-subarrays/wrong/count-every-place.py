def count_distinct(nums, k, p):
    count = 0
    for start in range(len(nums)):
        divisible = 0
        for end in range(start, len(nums)):
            if nums[end] % p == 0:
                divisible += 1
            if divisible > k:
                break
            count += 1
    return count
