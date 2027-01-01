def get_sneaky_numbers(nums: list[int]) -> list[int]:
    # Wrong on purpose: only compares each value with the one right before it.
    sneaky = []
    for i in range(1, len(nums)):
        if nums[i] == nums[i - 1]:
            sneaky.append(nums[i])
    return sneaky
