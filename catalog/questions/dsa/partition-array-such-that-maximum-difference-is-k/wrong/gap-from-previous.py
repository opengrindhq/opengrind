def partition_array(nums: list[int], k: int) -> int:
    # Wrong on purpose: each number is compared with the one before it, not with the group's first number.
    groups = 0
    previous = None
    for x in sorted(nums):
        if previous is None or x - previous > k:
            groups += 1
        previous = x
    return groups
