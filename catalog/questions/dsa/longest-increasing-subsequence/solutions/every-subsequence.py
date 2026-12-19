def length_of_lis(nums: list[int]) -> int:
    n = len(nums)
    best = 0
    # Each bit of mask says whether that value is kept.
    for mask in range(1, 1 << n):
        picked = [nums[i] for i in range(n) if (mask >> i) & 1]
        rising = True
        for k in range(1, len(picked)):
            if picked[k - 1] >= picked[k]:
                rising = False
                break
        if rising:
            best = max(best, len(picked))
    return best
