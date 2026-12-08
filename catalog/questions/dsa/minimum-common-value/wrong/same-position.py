def get_common(nums1: list[int], nums2: list[int]) -> int:
    # Wrong on purpose: compares only the values at the same index.
    for a, b in zip(nums1, nums2):
        if a == b:
            return a
    return -1
