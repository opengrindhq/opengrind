def min_zero_array(nums: list[int], queries: list[list[int]]) -> int:
    values = list(nums)
    if all(v == 0 for v in values):
        return 0
    for k, (left, right, val) in enumerate(queries, start=1):
        # Mistake: every position in the range is lowered, whether or not it should be.
        for j in range(left, right + 1):
            values[j] -= val
        if all(v == 0 for v in values):
            return k
    return -1
