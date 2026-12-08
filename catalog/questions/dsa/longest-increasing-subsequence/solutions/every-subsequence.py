def length_of_lis(nums: list[int]) -> int:
    n = len(nums)
    best = 0
    for mask in range(1, 1 << n):
        picked = [nums[i] for i in range(n) if (mask >> i) & 1]
        if all(a < b for a, b in zip(picked, picked[1:])):
            best = max(best, len(picked))
    return best
