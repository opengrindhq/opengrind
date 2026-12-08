def min_number(nums1: list[int], nums2: list[int]) -> int:
    shared = set(nums1) & set(nums2)
    if shared:
        # A single digit always beats any two-digit number.
        return min(shared)
    smallest1, smallest2 = min(nums1), min(nums2)
    return min(smallest1, smallest2) * 10 + max(smallest1, smallest2)
