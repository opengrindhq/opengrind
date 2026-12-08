def max_selected_elements(nums: list[int]) -> int:
    # Wrong on purpose: equal values are merged, so two elements of the same value count as one.
    best = {}
    for value in sorted(set(nums)):
        keep = 1 + best.get(value - 1, 0)
        bump = 1 + best.get(value, 0)
        best[value] = max(best.get(value, 0), keep)
        best[value + 1] = max(best.get(value + 1, 0), bump)
    return max(best.values())
