def divide_array(nums: list[int]) -> bool:
    # Wrong on purpose: the list is read two at a time as it stands, without sorting it first.
    for i in range(0, len(nums), 2):
        if nums[i] != nums[i + 1]:
            return False
    return True
