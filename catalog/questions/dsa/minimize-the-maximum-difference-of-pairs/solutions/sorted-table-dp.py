def minimize_max(nums: list[int], p: int) -> int:
    values = sorted(nums)
    inf = float("inf")  # too few values for that many pairs
    # row[k] is the smallest widest gap that k pairs can have, using only the first i sorted values.
    older = [0] + [inf] * p  # the first 0 values
    prior = [0] + [inf] * p  # the first 1 value
    for i in range(2, len(values) + 1):
        left = values[i - 2]
        right = values[i - 1]
        gap = right - left
        row = [0] + [inf] * p
        for k in range(1, p + 1):
            skip = prior[k]  # the newest value stays alone
            before = older[k - 1]  # or it pairs with the value before it, on top of k - 1 pairs
            widest = max(before, gap)
            row[k] = min(skip, widest)
        older, prior = prior, row
    return prior[p]
