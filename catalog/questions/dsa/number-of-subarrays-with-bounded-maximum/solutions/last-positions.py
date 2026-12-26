def num_subarray_bounded_max(nums, left, right):
    total = 0
    last_blocker = -1  # latest position holding a value above right
    last_inside = -1   # latest position holding a value in range
    for i, x in enumerate(nums):
        if x > right:
            last_blocker = i
        elif x >= left:
            last_inside = i
        # Pieces ending here start after the blocker and no later than the latest in-range position.
        starts = max(0, last_inside - last_blocker)
        total += starts
    return total
