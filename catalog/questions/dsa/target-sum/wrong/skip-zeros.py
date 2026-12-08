def find_target_sum_ways(nums: list[int], target: int) -> int:
    # Wrong on purpose: zeros are skipped, though each one can take either sign.
    total = sum(nums)
    if abs(target) > total or (total + target) % 2:
        return 0
    goal = (total + target) // 2
    ways = [0] * (goal + 1)
    ways[0] = 1
    for x in nums:
        if x == 0:
            continue
        for s in range(goal, x - 1, -1):
            ways[s] += ways[s - x]
    return ways[goal]
