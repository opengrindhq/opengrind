def target_indices(nums: list[int], target: int) -> list[int]:
    # Wrong on purpose: the right block of positions, numbered from 1 instead of 0.
    below = sum(1 for v in nums if v < target)
    equal = sum(1 for v in nums if v == target)
    return list(range(below + 1, below + equal + 1))
