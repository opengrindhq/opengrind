def subset_x_o_r_sum(nums: list[int]) -> int:
    n = len(nums)
    total = 0
    for mask in range(1 << n):  # bit i of mask says whether nums[i] is chosen
        chosen_xor = 0
        for i in range(n):
            if (mask >> i) & 1:
                chosen_xor ^= nums[i]
        total += chosen_xor
    return total
