def xor_all_nums(nums1: list[int], nums2: list[int]) -> int:
    result = 0
    # Each number of nums1 has one copy for each number of nums2. Two copies cancel, so one stays only if that count is odd.
    if len(nums2) % 2 == 1:
        for a in nums1:
            result ^= a
    # A number of nums2 has one copy for each number of nums1.
    if len(nums1) % 2 == 1:
        for b in nums2:
            result ^= b
    return result
