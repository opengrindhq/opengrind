def intersection(nums1: list[int], nums2: list[int]) -> list[int]:
    first = set(nums1)  # every value of nums1, once
    common: set[int] = set()  # a set, so a repeat in nums2 adds nothing
    for y in nums2:
        shared = y in first
        if shared:
            common.add(y)
    return list(common)
