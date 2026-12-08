def min_xor(nums: list[int]) -> int:
    best = None
    for i in range(len(nums)):
        for j in range(i + 1, len(nums)):
            value = nums[i] ^ nums[j]
            if best is None or value < best:
                best = value
    return best
