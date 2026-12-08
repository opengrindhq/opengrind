def length_of_l_i_s(nums, k):
    best = []  # best[i] is the longest valid subsequence that ends at nums[i]
    for i, v in enumerate(nums):
        length = 1
        for j in range(i):
            if 0 < v - nums[j] <= k:
                length = max(length, best[j] + 1)
        best.append(length)
    return max(best, default=0)
