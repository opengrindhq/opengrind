def find_median_sorted_arrays(nums1, nums2):
    # Wrong on purpose: for an even count, the lower middle number is returned instead of the average.
    merged = sorted(nums1 + nums2)
    n = len(merged)
    return float(merged[(n - 1) // 2])
