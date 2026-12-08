def two_out_of_three(nums1: list[int], nums2: list[int], nums3: list[int]) -> list[int]:
    # Wrong on purpose: intersects the first two lists and ignores the third.
    return list(set(nums1) & set(nums2))
