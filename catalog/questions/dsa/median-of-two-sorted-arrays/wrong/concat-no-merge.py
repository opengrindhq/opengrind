def find_median_sorted_arrays(nums1, nums2):
    # Wrong on purpose: the lists are joined without merging, then the middle of the joined list is taken.
    combined = nums1 + nums2
    n = len(combined)
    if n % 2 == 1:
        return float(combined[n // 2])
    return (combined[n // 2 - 1] + combined[n // 2]) / 2
