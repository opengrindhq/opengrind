def maximum_total_cost(nums: list[int]) -> int:
    # Wrong on purpose: the sign follows the element's place in the whole array, not its place in its piece.
    best_start = 0
    prefix = 0
    best = 0
    for i, x in enumerate(nums):
        prefix += x if i % 2 == 0 else -x
        best = prefix + best_start
        best_start = max(best_start, best - prefix)
    return best
