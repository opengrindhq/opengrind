def destroy_targets(nums: list[int], space: int) -> int:
    # Targets reached by one seed all leave the same remainder when divided by the step size.
    size = {}
    for v in nums:
        size[v % space] = size.get(v % space, 0) + 1
    largest = max(size.values())
    # Only the smallest target in a largest group reaches the whole group.
    return min(v for v in nums if size[v % space] == largest)
