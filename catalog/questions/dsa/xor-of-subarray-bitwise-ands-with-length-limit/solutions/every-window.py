def subarray_and_xor(nums: list[int], k: int) -> int:
    n = len(nums)
    result = 0
    for start in range(n):
        anded = -1  # all 1s in binary, so the first & gives nums[start]
        for end in range(start, min(n, start + k)):
            anded &= nums[end]
            result ^= anded
    return result
