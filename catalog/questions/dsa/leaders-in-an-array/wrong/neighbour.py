def leaders(nums: list[int]) -> list[int]:
    # Wrong on purpose: only compares each element with the one right after it.
    result = [nums[i] for i in range(len(nums) - 1) if nums[i] > nums[i + 1]]
    result.append(nums[-1])
    return result
