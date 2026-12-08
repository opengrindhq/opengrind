def intersection(nums1: list[int], nums2: list[int]) -> list[int]:
    # Wrong on purpose: keeps every shared value, so a repeat in the first list shows up again.
    lookup = set(nums2)
    return [x for x in nums1 if x in lookup]
