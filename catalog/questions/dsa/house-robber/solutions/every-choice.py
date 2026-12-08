def rob(nums: list[int]) -> int:
    def best_from(i: int) -> int:
        if i >= len(nums):
            return 0
        return max(nums[i] + best_from(i + 2), best_from(i + 1))

    return best_from(0)
