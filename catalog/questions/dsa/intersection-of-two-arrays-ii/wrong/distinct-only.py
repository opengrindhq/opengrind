def intersect(nums1: list[int], nums2: list[int]) -> list[int]:
    # Wrong on purpose: keeps each common value once.
    seen = set(nums1)
    common = set()
    for value in nums2:
        if value in seen:
            common.add(value)
    return list(common)
