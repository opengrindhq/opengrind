def triangular_sum(nums: list) -> int:
    rounds = len(nums) - 1

    def value(level: int, index: int) -> int:
        # The entry at this index after `level` rounds, found with no saved results.
        if level == 0:
            return nums[index]
        left = value(level - 1, index)
        right = value(level - 1, index + 1)
        total = left + right
        digit = total % 10
        return digit

    return value(rounds, 0)
