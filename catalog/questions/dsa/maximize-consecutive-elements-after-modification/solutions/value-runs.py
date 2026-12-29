def max_selected_elements(nums: list[int]) -> int:
    ordered = sorted(nums)
    # best[v] is the longest run of picked final values that ends exactly at v.
    best = {}
    for value in ordered:
        raised = value + 1
        # All three are read before anything is written, so this element is used only once.
        below = best.get(value - 1, 0)
        here = best.get(value, 0)
        above = best.get(raised, 0)
        keep = 1 + below
        bump = 1 + here
        best[value] = max(here, keep)
        best[raised] = max(above, bump)
    return max(best.values())
