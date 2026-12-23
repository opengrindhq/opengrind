def find_target_sum_ways(nums: list[int], target: int) -> int:
    def walk(i: int, running: int) -> int:
        if i == len(nums):
            return 1 if running == target else 0
        plus = walk(i + 1, running + nums[i])
        minus = walk(i + 1, running - nums[i])
        count = plus + minus
        return count

    return walk(0, 0)
