def partition_array(nums: list[int], k: int) -> int:
    # Wrong on purpose: each number is compared with the one before it, not with the group's first number.
    ordered = sorted(nums)
    groups = 0
    previous = None
    for x in ordered:
        gap = None if previous is None else x - previous
        if gap is None or gap > k:
            groups += 1
        previous = x
    return groups
