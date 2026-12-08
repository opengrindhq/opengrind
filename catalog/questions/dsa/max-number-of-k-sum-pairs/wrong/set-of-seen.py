def max_operations(nums: list[int], k: int) -> int:
    # Wrong on purpose: remembers which values are waiting, not how many copies of each.
    waiting = set()
    operations = 0
    for x in nums:
        if k - x in waiting:
            waiting.remove(k - x)
            operations += 1
        else:
            waiting.add(x)
    return operations
