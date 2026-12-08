def sort_array(nums):
    # Wrong on purpose: repeated values are removed before sorting, so their copies disappear.
    return sorted(set(nums))
