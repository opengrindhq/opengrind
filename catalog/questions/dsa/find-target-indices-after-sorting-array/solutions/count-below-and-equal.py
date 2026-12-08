def target_indices(nums: list[int], target: int) -> list[int]:
    below = sum(1 for v in nums if v < target)
    equal = sum(1 for v in nums if v == target)
    return list(range(below, below + equal))
