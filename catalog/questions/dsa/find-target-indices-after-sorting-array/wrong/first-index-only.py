def target_indices(nums: list[int], target: int) -> list[int]:
    # Wrong on purpose: returns only the first position of the target after sorting.
    ordered = sorted(nums)
    if target in ordered:
        return [ordered.index(target)]
    return []
