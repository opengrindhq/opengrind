def minimum_added_integer(nums1: list[int], nums2: list[int]) -> int:
    # Wrong on purpose: the smallest candidate shift from the three smallest values, never checked against nums2.
    a = sorted(nums1)
    b = sorted(nums2)
    return min(b[0] - a[i] for i in range(3))
