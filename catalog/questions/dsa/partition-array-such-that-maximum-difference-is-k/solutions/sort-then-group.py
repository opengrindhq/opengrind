def partition_array(nums: list[int], k: int) -> int:
    ordered = sorted(nums)
    groups = 0
    start = None  # the first number of the open group, which is its smallest
    for x in ordered:
        gap = None if start is None else x - start
        if gap is None or gap > k:
            groups += 1
            start = x
    return groups
