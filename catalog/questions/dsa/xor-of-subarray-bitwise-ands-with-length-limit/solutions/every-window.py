def subarray_and_xor(nums: list[int], k: int) -> int:
    result = 0
    n = len(nums)
    for start in range(n):
        acc = -1
        for end in range(start, min(n, start + k)):
            acc &= nums[end]
            result ^= acc
    return result
