def halve_array(nums: list[int]) -> int:
    # Wrong on purpose: goes through the sorted numbers once and halves each one a single time.
    order = sorted(nums, reverse=True)
    total = sum(nums)
    goal = total / 2
    removed = 0
    ops = 0
    for i, biggest in enumerate(order):
        if removed >= goal:
            break
        half = biggest / 2
        removed += half
        ops += 1
    return ops
