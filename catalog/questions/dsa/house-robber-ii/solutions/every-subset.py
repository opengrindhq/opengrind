def rob(nums: list[int]) -> int:
    n = len(nums)
    best = 0
    for mask in range(1 << n):
        ok = True
        total = 0
        for i in range(n):
            if mask >> i & 1:
                if n > 1 and mask >> ((i + 1) % n) & 1:
                    ok = False
                    break
                total += nums[i]
        if ok:
            best = max(best, total)
    return best
