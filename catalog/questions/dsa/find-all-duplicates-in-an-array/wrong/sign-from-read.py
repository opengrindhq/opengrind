def find_duplicates(nums: list[int]) -> list[int]:
    # Wrong on purpose: marks the spot with the negative of the number read here, not the spot's own number.
    result = []
    for k in range(len(nums)):
        x = nums[k]
        i = abs(x) - 1
        if nums[i] < 0:
            result.append(i + 1)
        else:
            nums[i] = -x
    return result
