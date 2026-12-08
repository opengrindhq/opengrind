def find_kth_largest(nums, k):
    # Wrong on purpose: repeated values are removed first, so each value takes one place.
    return sorted(set(nums), reverse=True)[k - 1]
