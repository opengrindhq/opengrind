def intersect(nums1: list[int], nums2: list[int]) -> list[int]:
    # Wrong on purpose: checks membership but never uses up a match.
    seen = set(nums2)
    return [value for value in nums1 if value in seen]
