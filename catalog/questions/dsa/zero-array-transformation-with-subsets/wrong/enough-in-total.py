def min_zero_array(nums: list[int], queries: list[list[int]]) -> int:
    left_over = list(nums)
    if all(v == 0 for v in left_over):
        return 0
    for k, (left, right, val) in enumerate(queries, start=1):
        for j in range(left, right + 1):
            # Mistake: a query lowers by exactly val, so it can't take off just the part that is left.
            left_over[j] = max(0, left_over[j] - val)
        if all(v == 0 for v in left_over):
            return k
    return -1
