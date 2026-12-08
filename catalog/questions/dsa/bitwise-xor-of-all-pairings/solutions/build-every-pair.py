def xor_all_nums(nums1: list[int], nums2: list[int]) -> int:
    result = 0
    for a in nums1:
        for b in nums2:
            result ^= a ^ b
    return result
