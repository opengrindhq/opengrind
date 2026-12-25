def create_target_array(nums: list[int], index: list[int]) -> list[int]:
    target = []
    for value, pos in zip(nums, index):
        # Everything from pos onward moves one place right, then value goes in.
        target.insert(pos, value)
    return target
