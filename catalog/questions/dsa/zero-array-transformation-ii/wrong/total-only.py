def min_zero_array(nums: list[int], queries: list[list[int]]) -> int:
    need = sum(nums)
    if need == 0:
        return 0
    # Mistake: compares the total amount the queries can remove with the total of nums, never each element.
    total = 0
    for k, (l, r, val) in enumerate(queries, 1):
        total += val * (r - l + 1)
        if total >= need:
            return k
    return -1
