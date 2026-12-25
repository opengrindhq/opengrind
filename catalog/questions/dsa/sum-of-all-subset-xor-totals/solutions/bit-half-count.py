def subset_x_o_r_sum(nums: list[int]) -> int:
    half = 1 << (len(nums) - 1)  # half the number of subsets
    combined = 0
    for x in nums:
        combined |= x
    return combined * half
