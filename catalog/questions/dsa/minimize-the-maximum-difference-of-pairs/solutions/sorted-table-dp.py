def minimize_max(nums: list[int], p: int) -> int:
    values = sorted(nums)
    inf = float("inf")
    # Each row holds, for every pair count k, the smallest widest gap using the first i sorted values.
    two_back = [0] + [inf] * p  # the first 0 values
    one_back = list(two_back)  # the first 1 value
    for i in range(2, len(values) + 1):
        gap = values[i - 1] - values[i - 2]
        row = [0] * (p + 1)
        for k in range(1, p + 1):
            # Either the newest value stays unpaired, or it pairs with the value before it.
            row[k] = min(one_back[k], max(two_back[k - 1], gap))
        two_back, one_back = one_back, row
    return one_back[p]
