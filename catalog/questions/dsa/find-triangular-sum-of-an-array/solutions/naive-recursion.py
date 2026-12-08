def triangular_sum(nums: list) -> int:
    rounds = len(nums) - 1

    def value(level: int, index: int) -> int:
        # The entry at this index after the given number of rounds, found with no saved results.
        if level == 0:
            return nums[index]
        return (value(level - 1, index) + value(level - 1, index + 1)) % 10

    return value(rounds, 0)
