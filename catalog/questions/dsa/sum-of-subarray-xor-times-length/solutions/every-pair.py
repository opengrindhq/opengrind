def xor_length_sum(nums: list[int]) -> int:
    total = 0
    n = len(nums)
    for left in range(n):
        running = 0
        for right in range(left, n):
            running ^= nums[right]
            total += running * (right - left + 1)
    return total
