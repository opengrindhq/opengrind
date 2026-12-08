def get_common(nums1: list[int], nums2: list[int]) -> int:
    # Wrong on purpose: only the first value of nums1 is ever checked.
    return nums1[0] if nums1[0] in nums2 else -1
