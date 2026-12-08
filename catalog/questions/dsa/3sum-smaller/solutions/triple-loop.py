def count_triplets(nums, target):
    n = len(nums)
    total = 0
    for i in range(n):
        for j in range(i + 1, n):
            for k in range(j + 1, n):
                if nums[i] + nums[j] + nums[k] < target:
                    total += 1
    return total
