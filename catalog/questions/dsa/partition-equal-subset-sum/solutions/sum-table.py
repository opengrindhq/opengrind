def can_partition(nums: list[int]) -> bool:
    total = sum(nums)
    if total % 2:
        return False
    target = total // 2
    reach = [False] * (target + 1)
    reach[0] = True
    for x in nums:
        # Go down from the target so each number is used at most once.
        for s in range(target, x - 1, -1):
            rest = s - x
            if reach[rest]:
                reach[s] = True
    return reach[target]
