def max_selected_elements(nums: list[int]) -> int:
    # best[v] is the longest run of picked final values that ends exactly at v.
    best = {}
    for value in sorted(nums):
        keep = 1 + best.get(value - 1, 0)
        bump = 1 + best.get(value, 0)
        best[value] = max(best.get(value, 0), keep)
        best[value + 1] = max(best.get(value + 1, 0), bump)
    return max(best.values())
