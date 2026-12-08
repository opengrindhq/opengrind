def min_number(nums1: list[int], nums2: list[int]) -> int:
    # Wrong on purpose: never looks for a digit both lists share.
    a, b = min(nums1), min(nums2)
    return min(a, b) * 10 + max(a, b)
