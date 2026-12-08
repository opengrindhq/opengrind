def create_target_array(nums: list[int], index: list[int]) -> list[int]:
    target = []
    for value, pos in zip(nums, index):
        # Insert at the position; the values already there from pos onward move one place right.
        target.insert(pos, value)
    return target
