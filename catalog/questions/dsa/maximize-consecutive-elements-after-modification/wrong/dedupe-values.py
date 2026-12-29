def max_selected_elements(nums: list[int]) -> int:
    # Wrong on purpose: equal values are merged, so two elements of the same value count as one.
    ordered = sorted(set(nums))
    best = {}
    for value in ordered:
        raised = value + 1
        below = best.get(value - 1, 0)
        here = best.get(value, 0)
        above = best.get(raised, 0)
        keep = 1 + below
        bump = 1 + here
        best[value] = max(here, keep)
        best[raised] = max(above, bump)
    return max(best.values())
