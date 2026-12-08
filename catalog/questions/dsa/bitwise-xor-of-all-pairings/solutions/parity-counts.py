def xor_all_nums(nums1: list[int], nums2: list[int]) -> int:
    result = 0
    # Each number of nums1 appears once per number of nums2, so it survives only if nums2 has an odd length.
    if len(nums2) % 2 == 1:
        for a in nums1:
            result ^= a
    # The same holds for the numbers of nums2 and the length of nums1.
    if len(nums1) % 2 == 1:
        for b in nums2:
            result ^= b
    return result
