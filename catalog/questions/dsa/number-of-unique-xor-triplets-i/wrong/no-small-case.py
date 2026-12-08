def unique_xor_triplets(nums: list[int]) -> int:
    # Wrong on purpose: no special case for n = 1 or 2.
    return 1 << len(nums).bit_length()
