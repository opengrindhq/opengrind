def target_indices(nums: list[int], target: int) -> list[int]:
    # Wrong on purpose: reports positions in the list as given, forgetting that the list is sorted first.
    return [i for i, v in enumerate(nums) if v == target]
