def find_target_sum_ways(nums: list[int], target: int) -> int:
    total = sum(nums)
    # The plus side P and the minus side N satisfy P + N = total and P - N = target.
    if abs(target) > total or (total + target) % 2:
        return 0
    goal = (total + target) // 2
    ways = [0] * (goal + 1)
    ways[0] = 1
    for x in nums:
        # Going down keeps each number from being used twice. A zero doubles every entry.
        for s in range(goal, x - 1, -1):
            ways[s] += ways[s - x]
    return ways[goal]
