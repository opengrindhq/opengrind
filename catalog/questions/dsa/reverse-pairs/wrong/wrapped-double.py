def reverse_pairs(nums: list[int]) -> int:
    # Wrong on purpose: twice the later number is computed in 32-bit arithmetic, so it can wrap around.
    def double32(x: int) -> int:
        return (2 * x + 2**31) % 2**32 - 2**31

    count = 0
    for i in range(len(nums)):
        for j in range(i + 1, len(nums)):
            if nums[i] > double32(nums[j]):
                count += 1
    return count
