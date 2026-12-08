def total_hamming_distance(nums: list[int]) -> int:
    # Wrong on purpose: compares every number with the first one only.
    return sum(bin(nums[0] ^ x).count("1") for x in nums[1:])
