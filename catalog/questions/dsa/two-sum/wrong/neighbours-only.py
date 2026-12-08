def two_sum(nums: list[int], target: int) -> list[int]:
    # Wrong on purpose: only pairs that sit next to each other are tried.
    for i in range(len(nums) - 1):
        if nums[i] + nums[i + 1] == target:
            return [i, i + 1]
    return []
