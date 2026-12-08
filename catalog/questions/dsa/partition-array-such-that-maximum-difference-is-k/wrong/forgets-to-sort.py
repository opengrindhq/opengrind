def partition_array(nums: list[int], k: int) -> int:
    # Wrong on purpose: the numbers are used in the order given and never sorted.
    groups = 0
    start = None
    for x in nums:
        if start is None or x - start > k:
            groups += 1
            start = x
    return groups
