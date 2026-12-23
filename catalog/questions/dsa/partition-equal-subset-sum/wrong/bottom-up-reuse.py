def can_partition(nums: list[int]) -> bool:
    # Wrong on purpose: goes up from the smallest sum, so one number can be used many times.
    total = sum(nums)
    if total % 2:
        return False
    target = total // 2
    reach = [False] * (target + 1)
    reach[0] = True
    for x in nums:
        for s in range(x, target + 1):
            rest = s - x
            if reach[rest]:
                reach[s] = True
    return reach[target]
