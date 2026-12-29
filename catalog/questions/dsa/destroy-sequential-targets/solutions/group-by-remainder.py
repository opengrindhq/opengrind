def destroy_targets(nums: list[int], space: int) -> int:
    # Targets reached by one seed all leave the same remainder when divided by the step size.
    size = {}
    for v in nums:
        r = v % space
        count = size.get(r, 0) + 1
        size[r] = count
    largest = max(size.values())
    # Only the smallest value in a largest group reaches the whole group.
    answer = None
    for v in nums:
        r = v % space
        count = size[r]
        if count == largest and (answer is None or v < answer):
            answer = v
    return answer
