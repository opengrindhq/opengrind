def max_sum_div_three(nums: list[int]) -> int:
    best = 0
    n = len(nums)
    for mask in range(1 << n):
        total = 0
        for i in range(n):
            if mask >> i & 1:
                total += nums[i]
        if total % 3 == 0 and total > best:
            best = total
    return best
