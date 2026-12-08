def length_of_l_i_s(nums, k):
    # Wrong on purpose: the ordinary longest increasing subsequence, which ignores the step limit k.
    ends = []  # ends[i] is the longest increasing subsequence that ends at nums[i]
    for i, v in enumerate(nums):
        ends.append(1 + max((ends[j] for j in range(i) if nums[j] < v), default=0))
    return max(ends, default=0)
