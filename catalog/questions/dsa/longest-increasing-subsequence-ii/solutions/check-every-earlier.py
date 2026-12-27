def length_of_l_i_s(nums, k):
    best = []  # best[i] is the longest valid subsequence that ends at nums[i]
    for i, v in enumerate(nums):
        low = max(v - k, 0)  # v can follow any value from low up to v - 1
        found = 0
        for j in range(i):
            if low <= nums[j] < v:
                found = max(found, best[j])
        length = found + 1
        best.append(length)
    return max(best, default=0)
