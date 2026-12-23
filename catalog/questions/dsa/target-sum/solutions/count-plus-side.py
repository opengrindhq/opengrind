def find_target_sum_ways(nums: list[int], target: int) -> int:
    total = sum(nums)
    # The plus side P and the minus side N satisfy P + N = total and P - N = target.
    if abs(target) > total or (total + target) % 2:
        return 0
    goal = (total + target) // 2
    ways = [0] * (goal + 1)
    ways[0] = 1
    for x in nums:
        # Going down, ways[rest] has not counted this x yet, so x is used at most once.
        for s in range(goal, x - 1, -1):
            rest = s - x
            skip = ways[s]  # x goes on the minus side
            take = ways[rest]  # x goes on the plus side
            ways[s] = skip + take
    return ways[goal]
