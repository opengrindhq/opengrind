def xor_all_nums(nums1: list[int], nums2: list[int]) -> int:
    # Wrong on purpose: judges each array by its own length, not the other array's.
    result = 0
    if len(nums1) % 2 == 1:
        for a in nums1:
            result ^= a
    if len(nums2) % 2 == 1:
        for b in nums2:
            result ^= b
    return result
