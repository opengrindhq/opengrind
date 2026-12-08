def find_diagonal_order(nums: list[list[int]]) -> list[int]:
    # Wrong on purpose: each diagonal is read top to bottom instead of bottom to top.
    buckets: list[list[int]] = []
    for i, row in enumerate(nums):
        for j, value in enumerate(row):
            d = i + j
            if d == len(buckets):
                buckets.append([])
            buckets[d].append(value)
    out = []
    for bucket in buckets:
        out.extend(bucket)
    return out
