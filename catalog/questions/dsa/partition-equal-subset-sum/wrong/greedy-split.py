def can_partition(nums: list[int]) -> bool:
    # Wrong on purpose: sort from big to small and put each number into the lighter group.
    a = b = 0
    for x in sorted(nums, reverse=True):
        if a <= b:
            a += x
        else:
            b += x
    return a == b
