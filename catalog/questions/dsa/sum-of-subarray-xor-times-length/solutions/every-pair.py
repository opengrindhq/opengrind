def xor_length_sum(nums: list[int]) -> int:
    total = 0
    n = len(nums)
    for left in range(n):
        running = 0
        for right in range(left, n):
            running ^= nums[right]
            length = right - left + 1
            added = running * length
            total += added
    return total
