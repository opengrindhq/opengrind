def maximum_triplet_value(nums: list[int]) -> int:
    # wrong: the best value is returned even when it is negative
    best = None
    best_diff = None
    largest = nums[0]
    for t in range(1, len(nums)):
        x = nums[t]
        if best_diff is not None:
            value = best_diff * x
            if best is None or value > best:
                best = value
        diff = largest - x
        if best_diff is None or diff > best_diff:
            best_diff = diff
        largest = max(largest, x)
    return best
