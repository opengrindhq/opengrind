def count_triplets(nums, target):
    n = len(nums)
    count = 0
    for i in range(n):
        for j in range(i + 1, n):
            for k in range(j + 1, n):
                triple_sum = nums[i] + nums[j] + nums[k]
                if triple_sum < target:
                    count += 1
    return count
