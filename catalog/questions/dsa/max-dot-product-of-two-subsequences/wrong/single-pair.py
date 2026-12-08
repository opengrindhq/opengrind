def max_dot_product(nums1: list[int], nums2: list[int]) -> int:
    # Wrong on purpose: only one pair of values is ever used.
    return max(x * y for x in nums1 for y in nums2)
