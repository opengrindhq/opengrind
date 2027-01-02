def min_number(nums1: list[int], nums2: list[int]) -> int:
    # Wrong on purpose: returns the first digit it meets in both lists, not the smallest one.
    in_second = set(nums2)
    for digit in nums1:
        if digit in in_second:
            return digit
    a, b = min(nums1), min(nums2)
    return min(a, b) * 10 + max(a, b)
