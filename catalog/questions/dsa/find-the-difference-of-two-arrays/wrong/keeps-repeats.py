def find_difference(nums1, nums2):
    # Wrong on purpose: repeated values are kept in each answer.
    only1 = [x for x in nums1 if x not in nums2]
    only2 = [x for x in nums2 if x not in nums1]
    return [only1, only2]
