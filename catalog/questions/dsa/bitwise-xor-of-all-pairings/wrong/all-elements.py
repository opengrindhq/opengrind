def xor_all_nums(nums1: list[int], nums2: list[int]) -> int:
    # Wrong on purpose: XORs every number once, ignoring how many pairs each one is part of.
    result = 0
    for x in nums1 + nums2:
        result ^= x
    return result
