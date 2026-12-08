def intersect(nums1: list[int], nums2: list[int]) -> list[int]:
    # Wrong on purpose: keeps each common value once.
    return list(set(nums1) & set(nums2))
