def min_operations_to_make_median_k(nums, k):
    # Wrong on purpose: moves only the median itself and forgets the values on its side that sit above k.
    s = sorted(nums)
    return abs(s[len(s) // 2] - k)
