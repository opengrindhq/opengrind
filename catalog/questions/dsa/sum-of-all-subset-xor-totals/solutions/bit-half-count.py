def subset_x_o_r_sum(nums: list[int]) -> int:
    combined = 0
    for x in nums:
        combined |= x
    return combined * (1 << (len(nums) - 1))
