def can_partition(nums: list[int]) -> bool:
    # Wrong on purpose: a number is only used to reach sums strictly above itself.
    total = sum(nums)
    if total % 2:
        return False
    target = total // 2
    reach = [False] * (target + 1)
    reach[0] = True
    for x in nums:
        for s in range(target, x, -1):
            if reach[s - x]:
                reach[s] = True
    return reach[target]
