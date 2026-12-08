def find_diagonal_order(nums: list[list[int]]) -> list[int]:
    # Wrong on purpose: only columns up to the first row's width are read.
    width = len(nums[0])
    buckets: list[list[int]] = [[] for _ in range(width + len(nums))]
    for i, row in enumerate(nums):
        for j in range(min(len(row), width)):
            buckets[i + j].append(row[j])
    out = []
    for bucket in buckets:
        out.extend(reversed(bucket))
    return out
