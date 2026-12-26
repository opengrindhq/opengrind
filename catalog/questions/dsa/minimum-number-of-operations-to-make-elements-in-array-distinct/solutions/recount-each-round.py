def minimum_operations(nums: list[int]) -> int:
    steps = 0
    while True:
        rest = nums[3 * steps:]
        different = set(rest)
        if len(different) == len(rest):
            return steps
        steps += 1
