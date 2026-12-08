def minimum_operations(nums: list[int]) -> int:
    steps = 0
    while True:
        rest = nums[3 * steps:]
        if len(set(rest)) == len(rest):
            return steps
        steps += 1
