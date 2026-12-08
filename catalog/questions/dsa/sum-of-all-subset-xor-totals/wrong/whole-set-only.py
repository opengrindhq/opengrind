def subset_x_o_r_sum(nums: list[int]) -> int:
    # Wrong on purpose: only the subset that takes every element is counted.
    x = 0
    for v in nums:
        x ^= v
    return x
