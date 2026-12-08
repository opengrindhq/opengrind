def rob(nums: list[int]) -> int:
    # Wrong on purpose: always takes the richest shop that is still allowed.
    blocked = set()
    total = 0
    for i in sorted(range(len(nums)), key=lambda k: nums[k], reverse=True):
        if i in blocked:
            continue
        total += nums[i]
        blocked.update({i - 1, i, i + 1})
    return total
