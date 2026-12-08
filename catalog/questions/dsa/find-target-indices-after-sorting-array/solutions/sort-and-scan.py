def target_indices(nums: list[int], target: int) -> list[int]:
    ordered = sorted(nums)
    return [i for i, v in enumerate(ordered) if v == target]
