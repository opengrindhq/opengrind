def minimum_operations(nums: list[int], target: list[int]) -> int:
    # d is how far each entry must move. Going from one entry's move to the next (starting from zero, and
    # ending back at zero) gives the changes that operations have to account for.
    total = 0
    prev = 0
    for a, b in zip(nums, target):
        d = b - a
        total += abs(d - prev)
        prev = d
    total += abs(prev)
    # Each operation can reduce the total change by at most two, and two always suffice.
    return total // 2
