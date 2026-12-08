def intersection(nums1: list[int], nums2: list[int]) -> list[int]:
    first = set(nums1)
    return list({y for y in nums2 if y in first})
