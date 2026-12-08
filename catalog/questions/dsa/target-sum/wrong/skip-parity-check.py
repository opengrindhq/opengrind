def find_target_sum_ways(nums: list[int], target: int) -> int:
    # Wrong on purpose: no parity check, so an odd total plus target rounds the goal down.
    total = sum(nums)
    if abs(target) > total:
        return 0
    goal = (total + target) // 2
    ways = [0] * (goal + 1)
    ways[0] = 1
    for x in nums:
        for s in range(goal, x - 1, -1):
            ways[s] += ways[s - x]
    return ways[goal]
