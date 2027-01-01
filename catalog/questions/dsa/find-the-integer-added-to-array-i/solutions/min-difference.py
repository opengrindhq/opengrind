def added_integer(nums1: list[int], nums2: list[int]) -> int:
    low1, low2 = nums1[0], nums2[0]
    for i in range(1, len(nums1)):
        value1, value2 = nums1[i], nums2[i]
        low1 = min(low1, value1)
        low2 = min(low2, value2)
    return low2 - low1  # the lowest value of nums1 became the lowest value of nums2
