def rob(nums: list[int]) -> int:
    def best_from(i: int) -> int:
        # The most coins from shop i and every shop after it.
        if i >= len(nums):
            return 0
        rest = best_from(i + 2)  # robbing shop i rules out shop i + 1
        take = nums[i] + rest
        skip = best_from(i + 1)
        best = max(take, skip)
        return best

    return best_from(0)
