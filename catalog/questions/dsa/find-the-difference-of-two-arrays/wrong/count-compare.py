def find_difference(nums1, nums2):
    # Wrong on purpose: a value is kept when it appears more often in one list than in the other.
    only1 = sorted({x for x in nums1 if nums1.count(x) > nums2.count(x)})
    only2 = sorted({x for x in nums2 if nums2.count(x) > nums1.count(x)})
    return [only1, only2]
