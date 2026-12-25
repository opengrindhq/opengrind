def create_target_array(nums: list[int], index: list[int]) -> list[int]:
    # Wrong on purpose: writes each value over whatever is at its position, and moves nothing.
    target = [0] * len(nums)
    for value, pos in zip(nums, index):
        target[pos] = value
    return target
