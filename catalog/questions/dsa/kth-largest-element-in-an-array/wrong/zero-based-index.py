def find_kth_largest(nums, k):
    # Wrong on purpose: index k is read as if it were the kth place.
    return sorted(nums, reverse=True)[k]
