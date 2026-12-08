def combination_sum4(nums: list[int], target: int) -> int:
    def count(remaining: int) -> int:
        if remaining == 0:
            return 1
        return sum(count(remaining - x) for x in nums if x <= remaining)

    return count(target)
