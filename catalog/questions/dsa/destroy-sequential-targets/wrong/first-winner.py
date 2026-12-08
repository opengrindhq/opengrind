def destroy_targets(nums: list[int], space: int) -> int:
    # Wrong on purpose: returns the first listed target in a largest group, not the smallest one.
    size = {}
    for v in nums:
        size[v % space] = size.get(v % space, 0) + 1
    largest = max(size.values())
    for v in nums:
        if size[v % space] == largest:
            return v
