def xor_all_nums(nums1: list[int], nums2: list[int]) -> int:
    # Wrong on purpose: the numbers of nums2 never count.
    result = 0
    if len(nums2) % 2 == 1:
        for a in nums1:
            result ^= a
    return result
