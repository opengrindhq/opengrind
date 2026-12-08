def is_zero_array(nums: list[int], queries: list[list[int]]) -> bool:
    values = list(nums)
    for l, r in queries:
        for i in range(l, r + 1):
            if values[i] > 0:
                values[i] -= 1
    return all(v == 0 for v in values)
