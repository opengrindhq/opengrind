def find_target_sum_ways(nums: list[int], target: int) -> int:
    def walk(i: int, running: int) -> int:
        if i == len(nums):
            return 1 if running == target else 0
        return walk(i + 1, running + nums[i]) + walk(i + 1, running - nums[i])

    return walk(0, 0)
