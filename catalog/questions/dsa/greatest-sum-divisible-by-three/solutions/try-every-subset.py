def max_sum_div_three(nums: list[int]) -> int:
    # Try every subset, and keep the largest sum that divides by three.
    n = len(nums)
    best = 0
    for mask in range(1 << n):
        # Bit i of mask says whether nums[i] is taken.
        taken = []
        total = 0
        for i in range(n):
            if mask >> i & 1:
                taken.append(nums[i])
                total += nums[i]
        left = total % 3
        if left == 0 and total > best:
            best = total
    return best
