def create_target_array(nums: list[int], index: list[int]) -> list[int]:
    # Wrong on purpose: writes each value over the slot at its index instead of inserting it.
    target = [0] * len(nums)
    for value, pos in zip(nums, index):
        target[pos] = value
    return target
