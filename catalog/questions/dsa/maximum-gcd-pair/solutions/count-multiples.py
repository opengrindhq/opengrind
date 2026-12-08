def max_gcd_pair(nums: list[int]) -> int:
    top = max(nums)
    count = [0] * (top + 1)
    for x in nums:
        count[x] += 1
    for d in range(top, 0, -1):
        total = 0
        for m in range(d, top + 1, d):
            total += count[m]
            if total >= 2:
                break
        if total >= 2:
            return d
    return 1
