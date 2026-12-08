def get_sneaky_numbers(nums: list[int]) -> list[int]:
    # Wrong on purpose: only compares each value with the one right after it.
    sneaky = []
    for i in range(len(nums) - 1):
        if nums[i] == nums[i + 1]:
            sneaky.append(nums[i])
    return sneaky
