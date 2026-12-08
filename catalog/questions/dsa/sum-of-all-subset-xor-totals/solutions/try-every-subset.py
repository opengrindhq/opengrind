def subset_x_o_r_sum(nums: list[int]) -> int:
    n = len(nums)
    total = 0
    for mask in range(1 << n):
        x = 0
        for i in range(n):
            if (mask >> i) & 1:
                x ^= nums[i]
        total += x
    return total
