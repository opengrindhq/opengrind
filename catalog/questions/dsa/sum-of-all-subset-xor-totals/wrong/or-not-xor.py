def subset_x_o_r_sum(nums: list[int]) -> int:
    # Wrong on purpose: each subset is combined with OR instead of XOR.
    n = len(nums)
    total = 0
    for mask in range(1 << n):
        combined = 0
        for i in range(n):
            if (mask >> i) & 1:
                combined |= nums[i]
        total += combined
    return total
